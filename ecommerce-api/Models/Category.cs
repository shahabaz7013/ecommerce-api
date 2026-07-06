using System.ComponentModel.DataAnnotations.Schema;

namespace ecommerce_api.Models
{
    [Table("category")]
    public class Category
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("name")]
        public string Name { get; set; } = string.Empty;

        [Column("icon")]
        public string Icon { get; set; } = string.Empty;
    }
}
