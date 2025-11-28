using System;

namespace proj
{
    public class Car
    {
        public int Id { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public decimal? Discount { get; set; }
        public string Store { get; set; }
        public int? Count { get; set; }

        // Свойства для отображения
        public string DiscountDisplay => Discount.HasValue ? $"{Discount.Value}%" : "0%";
        public string CountDisplay => Count?.ToString() ?? "0";
    }
}