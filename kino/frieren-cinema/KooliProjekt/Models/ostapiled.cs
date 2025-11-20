namespace KooliProjekt.Models
{
    public class Ostapiletid
    {
        public int Id { get; set; }                // Primary key
        public string TicketName { get; set; }     // Name of the ticket
        public decimal Price { get; set; }         // Price of the ticket

        // Foreign key to the seat
        public int SeatId { get; set; }
        public Seat Seat { get; set; }             // Navigation property to the Seat

        // Additional fields for ticket details
        public DateTime DatePurchased { get; set; }
    }
}
