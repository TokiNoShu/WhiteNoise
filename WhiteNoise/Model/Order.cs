using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WhiteNoise.Model
{
    [Table("Orders")]
    public class Order
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OrderId { get; set; }

        public int? UserId { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.Now;

        [Required]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal TotalAmount { get; set; }

        [Required]
        [MaxLength(200)]
        public string CustomerName { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? Email { get; set; }

        [Required]
        [MaxLength(50)]
        public string Status { get; set; } = "Pending"; //Pending, Paid, Shipped, Delivered, Canceled

        [MaxLength(50)]
        public string? PaymentMethod { get; set; }

        [Required]
        [MaxLength(300)]
        public string ShippingAddress { get; set; } = string.Empty;

        [MaxLength(20)]
        public string? ContactPhone { get; set; }

        [ForeignKey("UserId")]
        public virtual User? User { get; set; }

        public virtual ICollection<OrderItem> OrderItems { get; set; } = [];
        public virtual ICollection<Payment> Payments { get; set; } = [];
    }
}