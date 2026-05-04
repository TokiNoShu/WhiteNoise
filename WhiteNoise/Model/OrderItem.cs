using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WhiteNoise.Model
{
    [Table("OrderItems")]
    public class OrderItem
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OrderItemId { get; set; }

        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public int? ProductSerialNumberId { get; set; }
        [Required]
        public int Quantity { get; set; }



        [NotMapped]
        public decimal Total => Quantity * PriceAtPurchase;

        [NotMapped]
        public string SerialNumber => ProductSerialNumber?.SerialNumber ?? "—";

        [NotMapped]
        public string WarrantyExpiryDate
        {
            get
            {
                if (ProductSerialNumber?.SoldDate == null) return "—";
                if (Product?.Warranty == null) return "—";
                var expiry = ProductSerialNumber.SoldDate.Value.AddDays(Product.Warranty.DurationInDays);
                return expiry.ToString("dd.MM.yyyy");
            }
        }



        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal PriceAtPurchase { get; set; }

        [ForeignKey("ProductSerialNumberId")]
        public virtual ProductSerialNumber? ProductSerialNumber { get; set; }

        [ForeignKey("OrderId")]
        public virtual Order? Order { get; set; }

        [ForeignKey("ProductId")]
        public virtual Product? Product { get; set; }
    }
}