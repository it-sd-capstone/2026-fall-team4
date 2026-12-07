using EventTicketFlow.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventTicketFlow.Controllers;

[Authorize]
public class CheckInController : Controller
{
    private readonly AppDbContext _context;

    public CheckInController(AppDbContext context)
    {
        _context = context;
    }

    // Checkin person to event if authorized user scans qr code link
    [HttpGet("/CheckIn/{uuid}")]
    public async Task<IActionResult> Index(Guid uuid)
    {
        var ticket = await _context.PurchasedTickets
            .Include(t => t.Customer)
            .Include(t => t.TicketType)
            .ThenInclude(tt => tt.Event)
            .ThenInclude(e => e.Owner)
            .FirstOrDefaultAsync(t => t.CheckinUUID == uuid);

        if (ticket == null)
        {
            return NotFound();
        }
        // Check if user is authorized to do checkin
        bool authorized = User.IsInRole("Admin") || ticket.TicketType!.Event!.Owner!.UserName == User.Identity!.Name;

        if (!authorized)
        {
            return Forbid();
        }
        // Check if ticket is already checked in
        if (ticket.CheckInDate != null)
        {
            return View("AlreadyCheckedIn", ticket);
        }

        // If none of conditions above apply, checkin person and show success page
        ticket.CheckInDate = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return View(ticket);

    }
}