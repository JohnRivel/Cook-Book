using System.ComponentModel.DataAnnotations;

namespace CookBook.Models
{
    public enum RecipeCategory
    {
        Breakfast,
        Lunch,
        Dinner,
        Dessert
    }

    public class Recipe
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please enter a recipe title.")]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter a description.")]
        [StringLength(300)]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please list the ingredients.")]
        public string Ingredients { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter the cooking instructions.")]
        public string Instructions { get; set; } = string.Empty;

        [Required]
        public RecipeCategory Category { get; set; }

        [Range(1, 600, ErrorMessage = "Prep time must be between 1 and 600 minutes.")]
        public int PrepTimeMinutes { get; set; }

        [Range(1, 50)]
        public int Servings { get; set; } = 4;

        public string CreatedBy { get; set; } = string.Empty;
    }
}
