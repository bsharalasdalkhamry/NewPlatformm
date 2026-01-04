using NewPlatform.Models;

namespace NewPlatform.cartvm
{
    public class SupplierCartGroupViewModel
    {
        public Supplier Supplier { get; set; }
        public List<CartItem> Items { get; set; }

        public decimal Total =>
            Items.Sum(i => i.Quantity * i.PriceAtTime);
    }
}