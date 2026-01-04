using NewPlatform.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace NewPlatform.cartvm
{
    public class CheckoutViewModel
    {
        // بيانات المورد
        public Supplier Supplier { get; set; }

        // عناصر السلة الخاصة بهذا المورد
        public List<CartItem> Items { get; set; } = new();

        // مدخلات العميل
        public string DeliveryAddress { get; set; }
        public DateTime? DeliveryDate { get; set; }

        // حساب المجموع (بدون شحن)
        public decimal Total =>
            Items.Sum(i => i.Quantity * i.PriceAtTime);
    }
}
