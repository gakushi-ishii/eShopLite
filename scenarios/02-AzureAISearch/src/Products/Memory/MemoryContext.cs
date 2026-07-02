using Azure.Search.Documents.Indexes;
using DataEntities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.VectorData;
using Microsoft.SemanticKernel.Connectors.AzureAISearch;
using Products.Models;
using SearchEntities;
using System.Text;
using System.Text.Json;
using VectorEntities;

namespace Products.Memory;

public class MemoryContext
{
    private ILogger _logger;
    public IChatClient? _chatClient;
    public IEmbeddingGenerator<string, Embedding<float>>? _embeddingGenerator;
    public SearchIndexClient? _azureSearchIndexClient;
    // Collection for storing and searching product vectors in the memory context
    public VectorStoreCollection<string, ProductVector> _productsCollection;
    private string _systemPrompt = "";
    private bool _isMemoryCollectionInitialized = false;

    public MemoryContext(ILogger logger, IChatClient? chatClient, IEmbeddingGenerator<string, Embedding<float>>? embeddingGenerator, SearchIndexClient? azureSearchIndexClient)
    {
        _logger = logger;
        _chatClient = chatClient;
        _embeddingGenerator = embeddingGenerator;
        _azureSearchIndexClient = azureSearchIndexClient;

        _logger.LogInformation("Memory context created");
        _logger.LogInformation($"Chat Client is null: {_chatClient is null}");
        _logger.LogInformation($"Embedding Generator is null: {_embeddingGenerator is null}");
        _logger.LogInformation($"Azure Search Index Client  is null: {_azureSearchIndexClient is null}");
    }

    // Ensures the Azure AI Search vector collection exists and is assigned.
    // Safe to call multiple times; only creates the collection reference once.
    private async Task EnsureCollectionInitializedAsync()
    {
        if (_productsCollection is null)
        {
            var vectorProductStore = new AzureAISearchVectorStore(_azureSearchIndexClient);
            _productsCollection = vectorProductStore.GetCollection<string, ProductVector>("products");
            await _productsCollection.EnsureCollectionExistsAsync();
        }
    }

    // Builds the text that gets embedded for a product. Keep in sync between
    // the bulk indexer and the incremental upsert so vectors stay consistent.
    private static string BuildProductInfo(Product product) =>
        $"[{product.Name}] is a product that costs [{product.Price}] and is described as [{product.Description}]";

    // Embeds a single product and upserts it into the vector index. Called from the
    // create/update endpoints so semantic search reflects changes without a restart.
    public async Task<bool> UpsertProductAsync(Product product)
    {
        try
        {
            await EnsureCollectionInitializedAsync();

            var productInfo = BuildProductInfo(product);
            var result = await _embeddingGenerator.GenerateVectorAsync(productInfo);

            var productVector = new ProductVector
            {
                Id = product.Id.ToString(),
                Name = product.Name,
                Description = product.Description,
                Price = product.Price.ToString(),
                ImageUrl = product.ImageUrl,
                Vector = result
            };

            await _productsCollection.UpsertAsync(productVector);
            _logger.LogInformation("Product upserted to vector index: {Product}", product.Name);
            return true;
        }
        catch (Exception exc)
        {
            _logger.LogError(exc, "Error upserting product to vector index");
            return false;
        }
    }

    // Removes a product's vector from the index. Called from the delete endpoint so
    // deleted products stop appearing in semantic search results.
    public async Task<bool> DeleteProductAsync(int id)
    {
        try
        {
            await EnsureCollectionInitializedAsync();
            await _productsCollection.DeleteAsync(id.ToString());
            _logger.LogInformation("Product removed from vector index: {ProductId}", id);
            return true;
        }
        catch (Exception exc)
        {
            _logger.LogError(exc, "Error deleting product from vector index");
            return false;
        }
    }

    public async Task<bool> InitMemoryContextAsync(Context db)
    {
        _logger.LogInformation("Initializing memory context with Azure AI Search");

        await EnsureCollectionInitializedAsync();

        // define system prompt
        _systemPrompt = "あなたは役に立つアシスタントです。常に短くて面白いメッセージで返信します。答えがわからない場合は「わかりません」と答えます。アウトドアやキャンプ用品に関する質問にのみ回答します。それ以外の種類の質問については、アウトドアキャンプ用品に関する質問にのみお答えできることをユーザーに説明してください。チャットの会話内容は記憶しないでください。";

        _logger.LogInformation("Get a copy of the list of products");
        // get a copy of the list of products
        var products = await db.Product.ToListAsync();

        _logger.LogInformation("Filling products in memory");

        // iterate over the products and add them to the memory
        foreach (var product in products)
        {
            try
            {
                _logger.LogInformation("Adding product to memory: {Product}", product.Name);
                var productInfo = BuildProductInfo(product);

                var result = await _embeddingGenerator.GenerateVectorAsync(productInfo);

                // new product vector
                var productVector = new ProductVector
                {
                    Id = product.Id.ToString(),
                    Name = product.Name,
                    Description = product.Description,
                    Price = product.Price.ToString(),
                    ImageUrl = product.ImageUrl,
                    Vector = result
                };

                await _productsCollection.UpsertAsync(productVector);
                _logger.LogInformation("Product added to memory: {Product}", product.Name);
            }
            catch (Exception exc)
            {
                _logger.LogError(exc, "Error adding product to memory");
            }
        }

        _logger.LogInformation("DONE! Filling products in memory");
        return true;
    }

    public async Task<SearchResponse> Search(string search, Context db)
    {
        if (!_isMemoryCollectionInitialized)
        {
            await InitMemoryContextAsync(db);
            _isMemoryCollectionInitialized = true;
        }

        var response = new SearchResponse
        {
            Response = $"ご質問の答えがわかりません。ご質問: [{search}]"
        };

        try
        {
            var result = await _embeddingGenerator.GenerateVectorAsync(search);
            var vectorSearchQuery = result;

            // search the vector database for the most similar product        
            var sbFoundProducts = new StringBuilder();
            int productPosition = 1;

            await foreach (var resultItem in _productsCollection.SearchAsync(vectorSearchQuery, top: 3))
            {
                if (resultItem.Score > 0.5)
                {
                    int prodId = int.Parse(resultItem.Record.Id);
                    var product = await db.FindAsync<Product>(prodId);
                    if (product != null)
                    {
                        response.Products.Add(product);
                        sbFoundProducts.AppendLine($"- 商品 {productPosition}:");
                        sbFoundProducts.AppendLine($"  - 商品名: {product.Name}");
                        sbFoundProducts.AppendLine($"  - 説明: {product.Description}");
                        sbFoundProducts.AppendLine($"  - 価格: {product.Price}");
                        productPosition++;
                    }
                }
            }

            // let's improve the response message
            var prompt = @$"あなたはアウトドア商品の検索についてお客様をお手伝いする賢いアシスタントです。
以下の情報を使って、キャッチーでフレンドリーなメッセージを日本語で作成してください。
見つかった商品と検索条件を比較した内容を加えてください。
商品の詳細も含めてください。
    - ユーザーの質問: {search}
    - 見つかった商品: 
{sbFoundProducts}";

            var messages = new List<ChatMessage>
            {
                new(ChatRole.System, _systemPrompt),
                new(ChatRole.User, prompt)
            };

            _logger.LogInformation("{ChatHistory}", JsonSerializer.Serialize(messages));

            var resultPrompt = await _chatClient.GetResponseAsync(messages);
            response.Response = resultPrompt.Text!;

        }
        catch (Exception ex)
        {
            response.Response = $"エラーが発生しました: {ex.Message}";
            _logger.LogError(ex, "Error during search");
        }
        return response;
    }
}
