namespace NewPlatform.ViewMS
{
    public class SupplierDetailsViewModel
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public double AverageRating { get; set; }

        public int RatingsCount { get; set; }
        public string BackgroundImage { get; set; } = "/images/default-bg.png";
        public List<ProductAdViewModel> Products { get; set; } = new();
    }
}
