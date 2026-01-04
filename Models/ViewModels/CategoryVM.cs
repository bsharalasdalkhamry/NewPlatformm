namespace NewPlatform.Models.ViewModels
{
    public class CategoryVM
    {
        public required string Category { get; set; }
        public required Product FirstProduct { get; set; }
    }
}
