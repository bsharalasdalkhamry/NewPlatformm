namespace NewPlatform.ViewMS
{
    public class ProductAdViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public decimal Price { get; set; }
        public int SId { get; set; }
        public string SupplierName { get; set; } = null!;
        public string ImageUrl { get; set; } = null!;
    }

}
