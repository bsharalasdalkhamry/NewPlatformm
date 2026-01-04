namespace NewPlatform.ViewMS
{
    public class SliderByTypeViewModel
    {
        public string? Type { get; set; }
        public List<FeaturedProductViewModel> Products { get; set; } = new();
    }

}