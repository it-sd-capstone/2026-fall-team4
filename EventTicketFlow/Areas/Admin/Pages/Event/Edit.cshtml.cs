using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using EventTicketFlow.Models;
using EventTicketFlow.Data;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EventTicketFlow.Pages.EventPages;

public class EditModel : PageModel
{
    private readonly AppDbContext _context;

    public EditModel(AppDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Event Event { get; set; } = default!;

    [BindProperty]
    public TicketType TicketType { get; set; } = new();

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

        // Load the event's price
        var ticketType = await _context.TicketTypes.FirstOrDefaultAsync(t => t.EventId == id);
        if (ticketType != null)
        {
            TicketType = ticketType;
        }

        Event = eventEntity;
        LoadCategories();
        return Page();
    }

    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see https://aka.ms/RazorPagesCRUD.
    public async Task<IActionResult> OnPostAsync()
    {
        ModelState.Remove("Event.Owner");
        ModelState.Remove("Event.CreatedBy");
        if (Event.OpenDate == default)
        {
            ModelState.AddModelError("Event.OpenDate", "Choose a valid event start date and time.");
        }

        if (Event.CloseDate == default)
        {
            ModelState.AddModelError("Event.CloseDate", "Choose a valid event end date and time.");
        }
        else if (Event.OpenDate != default && Event.CloseDate <= Event.OpenDate)
        {
            ModelState.AddModelError("Event.CloseDate", "The event end must be after the event start.");
        }

        if (Event.CategoryId is null)
        {
            ModelState.AddModelError("Event.CategoryId", "Choose a category.");
        }

        if (!ModelState.IsValid)
        {
            LoadCategories();
            return Page();
        }

        var existingEvent = await _context.Events.FirstOrDefaultAsync(m => m.Id == Event.Id &&
        (m.Owner.UserName == User.Identity.Name || User.IsInRole("Admin")));
        if (existingEvent is null)
        {
            return NotFound();
        }

        // Update the price
        var existingTicketType = await _context.TicketTypes.FirstOrDefaultAsync(t => t.EventId == existingEvent.Id);
        if (existingTicketType != null)
        {
            existingTicketType.GeneralPrice = TicketType.GeneralPrice;
            existingTicketType.VipPrice = TicketType.VipPrice;
            existingTicketType.FastTrackPrice = TicketType.FastTrackPrice;
        }
        else
        {
            TicketType.Id = 0;
            TicketType.EventId = existingEvent.Id;
            _context.TicketTypes.Add(TicketType);
        }

        existingEvent.EventName = Event.EventName;
        existingEvent.EventDescription = Event.EventDescription;
        existingEvent.OpenDate = Event.OpenDate;
        existingEvent.CloseDate = Event.CloseDate;
        existingEvent.MaxTickets = Event.MaxTickets;
        existingEvent.CategoryId = Event.CategoryId;
        existingEvent.PhotoId = Event.PhotoId;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!EventExists(Event.Id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return RedirectToPage("./Index");
    }

    private void LoadCategories()
    {
        ViewData["Categories"] = new SelectList(_context.Categories
            .OrderBy(c => c.Name), "Id", "Name");
        ViewData["Photos"] = new SelectList(_context.Photos
            .OrderBy(p => p.Name), "Id", "Name");
    }

    private bool EventExists(int id)
    {
        return _context.Events.Any(m => m.Id == id &&
        (m.Owner.UserName == User.Identity.Name || User.IsInRole("Admin")));
    }
}