using System.ComponentModel.DataAnnotations;

namespace PriceQuotationApp.Models
{
    public class PriceQuotation
    {
        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Subtotal must be greater than 0")]
        public decimal? Subtotal { get; set; }

        [Required]
        [Range(0, 100, ErrorMessage = "Discount percent must be between 0 and 100")]
        public decimal? DiscountPercent { get; set; }

        public decimal DiscountAmount =>
            Subtotal.HasValue && DiscountPercent.HasValue
            ? Subtotal.Value * (DiscountPercent.Value / 100)
            : 0;

        public decimal Total =>
            Subtotal.HasValue
            ? Subtotal.Value - DiscountAmount
            : 0;
    }
}
