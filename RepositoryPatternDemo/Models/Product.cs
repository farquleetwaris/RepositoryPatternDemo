using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RepositoryPatternDemo.Models
{
    public class Product
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]  // Add this attribute
        public int Id { get; set; }

        public string Name { get; set; }
        public decimal Price { get; set; }
    }
}
