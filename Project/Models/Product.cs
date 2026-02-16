using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Project.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required]
        [MinLength(3)]
        [MaxLength(50)]
        public string Name { get; set; }

        [Range(0, 10000)]
        public decimal Price { get; set; }

        public string Description { get; set; }

        public decimal PriceTotal { get; set; }

        public int Rate { get; set; }

        public string? Image { get; set; }

        [NotMapped]
        public IFormFile file { get; set; }

        [NotMapped]
        [ValidateNever]
        public int CategoryId { get; set; }  // FIXED typo

        [ValidateNever]
        public Category Category { get; set; }
    }
}
