using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KooliProjekt.Data;
using KooliProjekt.Models;

namespace KooliProjekt.Controllers
{
    public class OstapiletidController : Controller
    {
        private readonly ApplicationDbContext _context;

        public OstapiletidController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Ostapiletid/Index
        public async Task<IActionResult> Index()
        {
            // Display all available seats (where IsTaken is false)
            var availableSeats = await _context.Seats
                .Where(s => !s.IsTaken)  // Only available seats
                .ToListAsync();

            return View(availableSeats);
        }

        // GET: /Ostapiletid/BuyTicket/{seatId}
        public async Task<IActionResult> BuyTicket(int seatId)
        {
            // Get the seat that the user wants to buy
            var seat = await _context.Seats.FindAsync(seatId);
            if (seat == null || seat.IsTaken)
            {
                return NotFound();  // If the seat doesn't exist or is already taken
            }

            // Create a new ticket (Ostapiletid)
            var ticket = new Ostapiletid
            {
                SeatId = seat.Id,
                TicketName = "Ticket for Row " + seat.Row + " Seat " + seat.Number,
                Price = seat.Price,
                DatePurchased = DateTime.Now
            };

            // Mark the seat as taken
            seat.IsTaken = true;

            // Save the ticket and seat changes
            _context.Add(ticket);
            _context.Update(seat);
            await _context.SaveChangesAsync();

            // Redirect to the "Success" page or another view
            return RedirectToAction("Success", new { ticketId = ticket.Id });
        }

        // GET: /Ostapiletid/Success/{ticketId}
        public async Task<IActionResult> Success(int ticketId)
        {
            // Get the ticket details to display after purchase
            var ticket = await _context.Ostapiletid
                .Include(t => t.Seat) // Include seat details with ticket
                .FirstOrDefaultAsync(t => t.Id == ticketId);

            if (ticket == null)
            {
                return NotFound();  // Ticket not found
            }

            return View(ticket);
        }
    }
}
