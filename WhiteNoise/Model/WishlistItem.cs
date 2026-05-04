using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WhiteNoise.Model
{
    [Table("WishlistItems")]
    public class WishlistItem
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int WishlistItemId { get; set; }

        public int WishlistId { get; set; }
        public int ProductId { get; set; }

        [ForeignKey("WishlistId")]
        public virtual Wishlist? Wishlist { get; set; }

        [ForeignKey("ProductId")]
        public virtual Product? Product { get; set; }
    }
}