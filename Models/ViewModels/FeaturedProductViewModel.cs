namespace NewPlatform.Models.ViewModels
{
    public class FeaturedProductViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
        public decimal Price { get; set; }
        public string MainImageUrl { get; set; } = "";
        public List<string> AllImages { get; set; } = new List<string>();
        public string ManufacturerName { get; set; } = "";
        public string ProductType { get; set; } = "";
    }

}
