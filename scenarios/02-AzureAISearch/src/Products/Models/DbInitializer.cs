using DataEntities;

namespace Products.Models
{
    public static class DbInitializer
    {
        public static void Initialize(Context context)
        {
            if (context.Product.Any())
                return;

            var products = new List<Product>
        {
            new Product { Name = "ソーラー充電式フラッシュライト", Description = "アウトドア愛好家にぴったりの優れた製品です", Price = 19.99m, ImageUrl = "product1.png" },
            new Product { Name = "トレッキングポール", Description = "キャンプやハイキングに最適です", Price = 24.99m, ImageUrl = "product2.png" },
            new Product { Name = "アウトドアレインジャケット", Description = "どんな天候でも暖かく快適に保ちます", Price = 49.99m, ImageUrl = "product3.png" },
            new Product { Name = "サバイバルキット", Description = "アウトドア冒険者には欠かせない必需品です", Price = 99.99m, ImageUrl = "product4.png" },
            new Product { Name = "アウトドアバックパック", Description = "アウトドアに必要なものをすべて収納できる完璧なバックパックです", Price = 39.99m, ImageUrl = "product5.png" },
            new Product { Name = "キャンプ用調理器具", Description = "屋外での調理に最適な調理器具セットです", Price = 29.99m, ImageUrl = "product6.png" },
            new Product { Name = "キャンプストーブ", Description = "屋外での調理に最適なストーブです", Price = 49.99m, ImageUrl = "product7.png" },
            new Product { Name = "キャンプランタン", Description = "キャンプサイトを明るく照らすのに最適なランタンです", Price = 19.99m, ImageUrl = "product8.png" },
            new Product { Name = "キャンプテント", Description = "キャンプ旅行に最適なテントです", Price = 99.99m, ImageUrl = "product9.png" },
        };

            context.AddRange(products);

            // sample add 500 products
            // context.AddRange(GetProductsToAdd(500, products));

            context.SaveChanges();
        }

        private static List<Product> GetProductsToAdd(int count, List<Product> baseProducts)
        {
            var productsToAdd = new List<Product>();
            for (int i = 1; i < count; i++)
            {
                foreach (var product in baseProducts)
                {
                    var newproduct = new Product
                    {
                        Name = $"{product.Name}-{i}",
                        Description = product.Description,
                        ImageUrl = product.ImageUrl,
                        Price = product.Price
                    };
                    productsToAdd.Add(newproduct);
                }
            }
            return productsToAdd;
        }
    }
}
