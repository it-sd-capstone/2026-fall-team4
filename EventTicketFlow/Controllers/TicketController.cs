using EventTicketFlow.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventTicketFlow.Controllers
{
    [Route("Ticket")]
    public class TicketController : Controller
    {
        private readonly AppDbContext _context;

        public TicketController(AppDbContext context)
        {
            _context = context;
        }

        // Show qr code page from email request
        [HttpGet("{id}")]
        public async Task<IActionResult> Index(Guid id)
        {
            var ticket = await _context.PurchasedTickets
                .Include(t => t.Customer)
                .Include(t => t.TicketType)
                .ThenInclude(tt => tt.Event)
                .FirstOrDefaultAsync(t => t.CheckinUUID == id);

            if (ticket == null)
            {
                return NotFound();
            }

            return View(ticket);
        }

    }

}
