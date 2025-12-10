using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace CinemaAppMVC.Models
{
    public class Movie
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Назва фільму є обов'язковою")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Назва має бути від 3 до 100 символів")]
        [Display(Name = "Назва фільму")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Жанр є обов'язковим")]
        [RegularExpression(@"^[A-Z]+[a-zA-Z\s]*$", ErrorMessage = "Жанр має починатися з великої літери і містити лише букви")]
        [Display(Name = "Жанр")]
        public string Genre { get; set; } = string.Empty;

        [StringLength(500)]
        [Display(Name = "Опис")]
        public string Description { get; set; } = string.Empty;

        [Range(1, 300, ErrorMessage = "Тривалість має бути від 1 до 300 хвилин")]
        [Display(Name = "Тривалість (хв)")]
        public int DurationMinutes { get; set; }

        [JsonIgnore]
        public ICollection<Session>? Sessions { get; set; }
    }
}
