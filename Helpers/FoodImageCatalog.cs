namespace NutriViet_XML.Helpers
{
    public static class FoodImageCatalog
    {
        private const string ImageBaseUrl = "https://images.unsplash.com/{0}?auto=format&fit=crop&w=500&q=80";

        private static readonly IReadOnlyDictionary<string, string> Images =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["Ức gà áp chảo"] = "photo-1532550907401-a500c9a57435",
                ["Cơm gạo lứt ức gà"] = "photo-1512058564366-18510be2db19",
                ["Cơm gạo lứt bò áp chảo"] = "photo-1546964124-0cce460f38ef",
                ["Cá hồi rau củ"] = "photo-1467003909585-2f8a72700288",
                ["Salad ức gà"] = "photo-1512621776951-a57141f2eefd",
                ["Salad cá ngừ"] = "photo-1546069901-ba9599a7e63c",
                ["Salad trứng"] = "photo-1505253716362-afaea1d3d1af",
                ["Trứng và bánh mì nguyên cám"] = "photo-1525351484163-7529414344d8",
                ["Yến mạch trái cây"] = "photo-1494597564530-871f2b93ac55",
                ["Yến mạch chuối"] = "photo-1571748982800-fa51082c2224",
                ["Granola sữa chua"] = "photo-1550594645-25c5bd703258",
                ["Sữa chua Hy Lạp trái cây"] = "photo-1488477181946-6428a0291777",
                ["Cơm gà Healthy"] = "photo-1512058564366-18510be2db19",
                ["Cơm bò rau củ"] = "photo-1546964124-0cce460f38ef",
                ["Bò lúc lắc rau củ"] = "photo-1544025162-d76694265947",
                ["Bò áp chảo khoai lang"] = "photo-1546833999-b9f581a1996d",
                ["Gà nướng khoai lang"] = "photo-1532550907401-a500c9a57435",
                ["Gà sốt tiêu đen"] = "photo-1604503468506-a8da13d82791",
                ["Gà sốt chanh"] = "photo-1518492104633-130d0cc84637",
                ["Gà áp chảo rau củ"] = "photo-1532550907401-a500c9a57435",
                ["Cá hồi sốt chanh"] = "photo-1519708227418-c8fd9a32b7a2",
                ["Cá hồi áp chảo"] = "photo-1467003909585-2f8a72700288",
                ["Cá thu nướng"] = "photo-1519708227418-c8fd9a32b7a2",
                ["Cá basa áp chảo"] = "photo-1535399831218-d5bd36d1a6b3",
                ["Cá ngừ áp chảo"] = "photo-1501595091296-3aa970afb3ff",
                ["Tôm rau củ"] = "photo-1709327515207-110f910e8913",
                ["Tôm áp chảo"] = "photo-1565680018434-b513d5e5fd47",
                ["Pasta ức gà"] = "photo-1612152328178-4a6c83d96429",
                ["Pasta cá ngừ"] = "photo-1473093295043-cdd812d0e601",
                ["Pasta bò"] = "photo-1551183053-bf91a1d81141",
                ["Bún thịt nướng Healthy"] = "photo-1559314809-0d155014e29e",
                ["Bún gà rau củ"] = "photo-1553163147-622ab57be1c7",
                ["Phở gà Healthy"] = "photo-1582878826629-29b7ad1cdc43",
                ["Miến gà"] = "photo-1701480253822-1842236c9a97",
                ["Cơm cá thu"] = "photo-1512058564366-18510be2db19",
                ["Cơm tôm rau củ"] = "photo-1515003197210-e0cd71810b5f",
                ["Khoai lang + trứng"] = "photo-1525351484163-7529414344d8",
                ["Sandwich gà Healthy"] = "photo-1528735602780-2552fd46c7af",
                ["Sandwich cá ngừ"] = "photo-1528735602780-2552fd46c7af",
                ["Wrap ức gà"] = "photo-1626700051175-6818013e1d4f",
                ["Protein Bowl"] = "photo-1512621776951-a57141f2eefd",
                ["Healthy Chicken Bowl"] = "photo-1547592180-85f173990554",
                ["Beef Nutrition Bowl"] = "photo-1544025162-d76694265947",
                ["Salmon Nutrition Bowl"] = "photo-1519708227418-c8fd9a32b7a2",
                ["Fruit Yogurt Bowl"] = "photo-1488477181946-6428a0291777",
                ["Overnight Oats"] = "photo-1494597564530-871f2b93ac55",
                ["Sinh tố chuối"] = "photo-1772476379214-51ae0dc2a9e5",
                ["Sinh tố dâu"] = "photo-1757597738356-11d378869593",
                ["Sinh tố bơ"] = "photo-1622704430673-59c152a9991c",
                ["Nước ép trái cây"] = "photo-1600271886742-f049cd451bba"
            };

        public static string GetImageUrl(string foodName)
        {
            return Images.TryGetValue(foodName.Trim(), out var imageId)
                ? string.Format(ImageBaseUrl, imageId)
                : "https://images.unsplash.com/photo-1490645935967-10de6ba17061?auto=format&fit=crop&w=500&q=80";
        }

        public static bool HasImage(string foodName)
        {
            return Images.ContainsKey(foodName.Trim());
        }

        public static bool IsGenericImage(string? imageUrl)
        {
            return string.IsNullOrWhiteSpace(imageUrl)
                || imageUrl.Contains("photo-1490645935967-10de6ba17061", StringComparison.OrdinalIgnoreCase)
                || imageUrl.Contains("photo-1546069901-ba9599a7e63c", StringComparison.OrdinalIgnoreCase);
        }
    }
}
