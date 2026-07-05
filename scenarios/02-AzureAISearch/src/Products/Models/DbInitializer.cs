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
            new Product { Name = "ソーラー充電式フラッシュライト", Description = "太陽光で充電できるアウトドア向けの高輝度フラッシュライト。防災用としても活躍します", Price = 2480m, ImageUrl = "product1.png" },
            new Product { Name = "トレッキングポール", Description = "登山やハイキングでの膝への負担を軽減する伸縮式トレッキングポールです", Price = 3980m, ImageUrl = "product2.png" },
            new Product { Name = "アウトドアレインジャケット", Description = "防水透湿素材を採用し、雨の日でも暖かく快適に過ごせるレインジャケットです", Price = 8900m, ImageUrl = "product3.png" },
            new Product { Name = "サバイバルキット", Description = "非常時やアウトドアの冒険に欠かせない道具を1つにまとめたサバイバルキットです", Price = 6480m, ImageUrl = "product4.png" },
            new Product { Name = "アウトドアバックパック", Description = "アウトドアに必要な荷物をすべて収納できる大容量バックパックです", Price = 7900m, ImageUrl = "product5.png" },
            new Product { Name = "キャンプ用調理器具セット", Description = "屋外での調理に便利な鍋・フライパンをまとめたクッキングセットです", Price = 4280m, ImageUrl = "product6.png" },
            new Product { Name = "キャンプストーブ", Description = "屋外での調理に最適なコンパクトなキャンプ用ストーブです", Price = 6980m, ImageUrl = "product7.png" },
            new Product { Name = "キャンプランタン", Description = "キャンプサイトを明るく照らす、長時間点灯できるランタンです", Price = 3480m, ImageUrl = "product8.png" },
            new Product { Name = "キャンプテント", Description = "設営が簡単で耐久性に優れた、キャンプ旅行に最適なテントです", Price = 19800m, ImageUrl = "product9.png" },
            new Product { Name = "充電式 LED ヘッドランプ", Description = "両手が自由になるUSB充電式のヘッドランプ。夜間の登山やキャンプ作業に便利です", Price = 2980m, ImageUrl = "product1.png" },
            new Product { Name = "カーボン製 軽量トレッキングポール", Description = "カーボン素材で驚くほど軽量。長時間の縦走登山でも疲れにくい上位モデルです", Price = 7980m, ImageUrl = "product2.png" },
            new Product { Name = "ゴアテックス マウンテンパーカー", Description = "厳しい山岳環境に対応する高性能防水シェル。冬山登山にも使える本格派です", Price = 18900m, ImageUrl = "product3.png" },
            new Product { Name = "携帯用ファーストエイドキット", Description = "軽量コンパクトな救急セット。登山やトレッキングの安全対策に欠かせません", Price = 3280m, ImageUrl = "product4.png" },
            new Product { Name = "60L 大容量登山バックパック", Description = "テント泊や縦走登山向けの60Lザック。荷重を分散する背面システムを搭載しています", Price = 14800m, ImageUrl = "product5.png" },
            new Product { Name = "チタン製クッカーセット", Description = "サビに強く超軽量なチタン製のクッカー。ソロキャンプや登山に最適です", Price = 5480m, ImageUrl = "product6.png" },
            new Product { Name = "シングルバーナー（ガスストーブ）", Description = "手のひらサイズに収納できる高火力のシングルバーナー。お湯もすぐに沸かせます", Price = 8480m, ImageUrl = "product7.png" },
            new Product { Name = "充電式 LED ランタン", Description = "無段階調光と長時間点灯に対応した充電式ランタン。停電時の備えにもなります", Price = 4980m, ImageUrl = "product8.png" },
            new Product { Name = "2人用ツーリングテント", Description = "軽量で持ち運びやすい2人用テント。ツーリングやソロキャンプにぴったりです", Price = 24800m, ImageUrl = "product9.png" },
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
