namespace NewPlatform.Models.ViewModels
{
    public class HomeDashboardViewModel
    {
        public List<FeaturedProductViewModel> FeaturedProducts { get; set; } = new List<FeaturedProductViewModel>();
        public List<CategoryViewModel> Categories { get; set; } = new List<CategoryViewModel>();
    }
}
