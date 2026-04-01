using System.ComponentModel.DataAnnotations;

namespace MoviesApp.DTO
{
    public class MovieCreateDto
    {
        [Required(ErrorMessage = "Title is required")]
        [RegularExpression(@"^[A-Z].*", ErrorMessage = "Title must start with a capital letter")]
        public string Title { get; set; }

        [Display(Name = "Release Year")]
        [Range(1900, 2025, ErrorMessage = "Release Year must be between 1900 and 2025")]
        public int ReleaseYear { get; set; }

        [RegularExpression(@"^(Action|Comedy|Drama|Horror|SciFi)$", ErrorMessage = "Genre must be: Action, Comedy, Drama, Horror or SciFi")]
        public string Genre { get; set; }

        [Display(Name = "Image URL")]
        public string ImgUrl { get; set; }
    }
}