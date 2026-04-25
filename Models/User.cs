using System.ComponentModel.DataAnnotations;

namespace GroceryListEdrick.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }

        public int CategoryId { get; set; }

        [Required]
        public string FirstName { get; set; }

        [Required]
        public string LastName { get; set; }

        public string Address { get; set; }

        [Required]
        public string UserName { get; set; }

        [Required]
        public string Password { get; set; }
    }
}