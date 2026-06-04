using System.ComponentModel.DataAnnotations;

namespace BLL.DTOs
{
    public class UserTypeDTO
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "Name is required")]
        [StringLength(50, ErrorMessage = "Name cannot exceed 50 characters")]
        public string Name { get; set; } = null!;
    }
}
