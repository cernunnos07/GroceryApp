using System.ComponentModel.DataAnnotations;

namespace GroceryListEdrick.Models
{
    public class GroceryItem
    {
        [Key]
        public int ProductId { get; set; }

        [Required]
        public int CategoryId { get; set; }

        [Required]
        public string ProdName { get; set; }

        [Required]
        public decimal Price { get; set; }
    }
}