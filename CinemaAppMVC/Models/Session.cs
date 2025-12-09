using System.ComponentModel.DataAnnotations;

namespace CinemaAppMVC.Models
{
    public class Session
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Вкажіть час початку")]
        [DataType(DataType.DateTime)]
        [Display(Name = "Час початку")]
        public DateTime StartTime { get; set; }

        [Range(0.01, 1000.00, ErrorMessage = "Ціна має бути від 0.01 до 1000 грн")]
        [Display(Name = "Ціна квитка")]
        public double TicketPrice { get; set; }

        [Range(1, 20, ErrorMessage = "У нас всього 20 залів")]
        [Display(Name = "Номер залу")]
        public int RoomNumber { get; set; }

        [Required]
        [Display(Name = "Фільм")]
        public int MovieId { get; set; }
        public Movie? Movie { get; set; }
    }
}
