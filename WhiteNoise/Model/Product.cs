using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WhiteNoise.Model
{
    [Table("Products")]
    public class Product
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ProductId { get; set; }

        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(2000)]
        public string? Description { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [Required]
        public int StockQuantity { get; set; }


        public int? WarrantyId { get; set; }

        public int CategoryId { get; set; }

        public int ManufacturerId { get; set; }

        public string? ImagePath { get; set; }



        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }



        [ForeignKey("WarrantyId")]
        public virtual Warranty? Warranty { get; set; }

        [ForeignKey("CategoryId")]
        public virtual Category? Category { get; set; }

        [ForeignKey("ManufacturerId")]
        public virtual Manufacturer? Manufacturer { get; set; }

        public virtual ICollection<ProductSpecification> Specifications { get; set; } = [];
        public virtual ICollection<CartItem> CartItems { get; set; } = [];
        public virtual ICollection<WishlistItem> WishlistItems { get; set; } = [];
        public virtual ICollection<OrderItem> OrderItems { get; set; } = [];
        public virtual ICollection<Review> Reviews { get; set; } = [];
        public virtual ICollection<ProductSerialNumber> SerialNumbers { get; set; } = [];

        public int? KeysCount { get; set; }
        public int? StringsCount { get; set; }
        public string? BodyShape { get; set; }
        public string? NeckMaterial { get; set; }
        public int? Diameter { get; set; }
        public string? DrumMaterial { get; set; }
        public string? DrumType { get; set; }
        public string? WindKey { get; set; }
        public string? WindMaterial { get; set; }
    }
}