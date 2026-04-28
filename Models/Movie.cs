using System.ComponentModel.DataAnnotations;

namespace Lab6.Models
{
    public class Movie
    {
        
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage = "Pole jest wymagane")]
        [MaxLength(50, ErrorMessage = "Zbyt długa nazwa")]
        public string Title { get; set; }

        [UIHint("LongText")]
        [Required(ErrorMessage = "Pole jest wymagane")]
        public string Description { get; set; }

        [UIHint("Stars")]
        [Range(1, 5, ErrorMessage = "Ocena musi być liczbą pomiędzy 1 a 5")]
        public int Rating { get; set; }
        public string? TrailerLink { get; set; }
        public Genre Genre { get; set; }
    }
}
