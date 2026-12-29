namespace Catalog.Data.Seed
{
    public static class InitialData
    {
        public static IEnumerable<Product> Products => new List<Product>
        {
            Product.Create(
                new Guid("11111111-1111-1111-1111-111111111111"),
                "iPhone 18",
                ["Smartphone", "Apple"],
                "Apple iPhone 18",
                "iphone-18.png",
                1200m),

            Product.Create(new Guid("22222222-2222-2222-2222-222222222222"),
                "Samsung Galaxy S23", ["Smartphone", "Samsung"],
                "Samsung Galaxy S23", "samsung-s23.png", 1000),

            Product.Create(new Guid("33333333-3333-3333-3333-333333333333"),
                "iPhone 14 Pro Max", ["Smartphone", "Apple"],
                "Apple iPhone 14 Pro Max", "iphone-14-pro-max.png", 600),

            Product.Create(new Guid("44444444-4444-4444-4444-444444444444"),
                "Tecno Camon", ["Smartphone", "Tecno"],
                "Tecno Camon", "tecno-camon.png", 250),

            Product.Create(new Guid("55555555-5555-5555-5555-555555555555"),
                "HTC 3", ["Smartphone", "HTC"],
                "HTC 3", "htc-3.png", 150),

            Product.Create(new Guid("66666666-6666-6666-6666-666666666666"),
                "iPhone 15 Pro", ["Smartphone", "Apple"],
                "Apple iPhone 15 Pro", "iphone-15-pro.png", 650)
        };
    }
}