using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Project.Models
{
    public class Category
    {
        public int id {  get; set; }

        [Column("varchar(50)")]
        [MaxLength(255)]
        [MinLength(3)]
        public string name { get; set; }

        public List<Product> Products { get; set; }

    }
}
