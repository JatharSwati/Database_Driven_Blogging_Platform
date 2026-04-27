using System.ComponentModel.DataAnnotations;

namespace Database_Driven_Blogging_Platform.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage ="The category name is Required")]
        [MaxLength(200, ErrorMessage = "Category name cannot exceed 200 characters")]
        public string Name { get; set; }

        public string? Description { get; set; }

        public ICollection<Post> Posts { get; set; }
    }
}
