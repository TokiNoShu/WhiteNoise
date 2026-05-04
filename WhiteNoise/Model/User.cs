using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace WhiteNoise.Model
{
    [Table("Users")]
    public class User
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int UserId { get; set; }

        [MaxLength(50)]
        public string? Login { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        public string Password { get; set; } = string.Empty;

        public string? Phone { get; set; }

        [Required]
        public string Role { get; set; } = "Customer";
        
        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public virtual Cart? Cart { get; set; }
        public virtual Wishlist? Wishlist { get; set; }
        public virtual ICollection<Order> Orders { get; set; } = [];
        public virtual ICollection<Review> Reviews { get; set; } = [];

    }
}
