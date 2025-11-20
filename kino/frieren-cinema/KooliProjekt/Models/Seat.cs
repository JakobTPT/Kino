namespace KooliProjekt.Models
{
    public class Seat
    {
        public int Id { get; set; }           // Primary key
        public int Row { get; set; }          // Row of the seat
        public int Number { get; set; }       // Seat number
        public bool IsTaken { get; set; }     // Whether the seat is taken or not
        public decimal Price { get; set; }    // Price for the seat

        // Foreign key to a Picture (if needed)
        public int? PictureId { get; set; }   // Optionally linked to a picture (for visualization)
        
    }
}
