using System.ComponentModel.DataAnnotations;

namespace BLL.DTOs
{
    public class CategoryDTO
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Category name is required")]
        [StringLength(50)]
        public string Name { get; set; } = null!;

        public string? Description { get; set; }
    }
}
