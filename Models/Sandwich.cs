using System.ComponentModel.DataAnnotations;

namespace WebAPISandwich.Models
{
    public class Sandwich
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }
        public double Price { get; set; }
    }
}
