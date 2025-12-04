using System.ComponentModel.DataAnnotations.Schema;

namespace ProductService.Entites
{
    [Table("products")]
    public class Product
    {
        [Column("id")]
        public int Id { get; set; }
        [Column("name")]
        public string Name { get; set; }
        [Column("stock")]
        public int Stock { get; set; }
        [Column("price")]
        public decimal Price { get; set; }
        [Column("categoryid")]
        public int CategoryId { get; set; }
    }
}
