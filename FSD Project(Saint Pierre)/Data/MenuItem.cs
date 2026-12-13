using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FSD_Project_Saint_Pierre_.Data
{
    public enum MenuType { Food, Drinks, Seasonal }

    public class MenuItem
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(300)]
        public string Description { get; set; } = string.Empty;

        [Range(0.01, 1000)]
        [Column(TypeName = "decimal(8,2)")]
        public decimal Price { get; set; }

        public MenuType MenuType { get; set; }

        [Required, StringLength(50)]
        public string Category { get; set; } = "Main Courses";

        public bool IsAvailable { get; set; } = true;
    }
}