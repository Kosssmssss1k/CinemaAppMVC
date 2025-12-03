namespace CinemaAppMVC.Models
{
    public class Session
    {
        public int Id { get; set; }
        public DateTime StartTime { get; set; } 
        public double TicketPrice { get; set; } 
        public int RoomNumber { get; set; } 
        public int MovieId { get; set; }
        public Movie? Movie { get; set; }
    }
}
