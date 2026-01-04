namespace NewPlatform.ViewMS
{
    public class AddSupplierRatingViewModel
    {
        public int OrderId { get; set; }

        public int SupplierUserId { get; set; }

        public int RatingValue { get; set; }   // 1 إلى 5
        public string? Comment { get; set; }
    }
}
