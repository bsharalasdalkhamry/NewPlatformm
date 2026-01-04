namespace NewPlatform.ViewMS
{
    public class HomeDashboardViewModel
    {
        public List<FeaturedProductViewModel> FeaturedProducts { get; set; } = new();
        public List<CategoryViewModel> Categories { get; set; } = new();
        public CountersViewModel Counters { get; set; } = new();
        // public List<SliderByTypeViewModel> SlidersByType { get; set; } = new();
        public List<ProductAdViewModel> AdsProducts { get; set; }
    }
}