using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using EventTicketFlow.Models;
using EventTicketFlow.Data;

namespace EventTicketFlow.Pages.EventPages;

public class DeleteModel : PageModel
{
    private readonly AppDbContext _context;

    public DeleteModel(AppDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Event Event { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var eventEntity = await _context.Events.FirstOrDefaultAsync(m => m.Id == id && 
        (m.Owner.UserName == User.Identity.Name || User.IsInRole("Admin")));
        if (eventEntity is null)
        {
            return NotFound();
        }

        Event = eventEntity;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var eventEntity = await _context.Events.FirstOrDefaultAsync(m => m.Id == id &&
        (m.Owner.UserName == User.Identity.Name || User.IsInRole("Admin")));
        if (eventEntity is not null)
        var eventEntity = await _context.Events.FindAsync(id);
        if (eventEntity is null)
        {
            return RedirectToPage("./Index");
        }

        // Events with ticket sales can't be deleted so purchase history is kept
        bool hasSales = await _context.PurchasedTickets
            .AnyAsync(p => p.TicketType != null && p.TicketType.EventId == id);

        if (hasSales)
        {
            Event = eventEntity;
            ModelState.AddModelError(string.Empty, "This event has ticket sales, so it can't be deleted.");
            return Page();
        }

        // Remove the event's ticket prices first since they point at the event
        var ticketTypes = _context.TicketTypes.Where(t => t.EventId == id);
        _context.TicketTypes.RemoveRange(ticketTypes);

        _context.Events.Remove(eventEntity);
        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }
}