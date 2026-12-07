using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using EventTicketFlow.Models;
using EventTicketFlow.Data;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EventTicketFlow.Pages.EventPages;

public class CreateModel : PageModel
{
    private readonly AppDbContext _context;

    public CreateModel(AppDbContext context)
    {
        _context = context;
    }

    public IActionResult OnGet()
    {
        Event = new Event
        {
            OpenDate = DateTime.Now,
            CloseDate = DateTime.Now.AddDays(1),
            MaxTickets = 1,
            Owner = _context.Users.Single(u => u.UserName == User.Identity.Name)
        };
        LoadCategories();
        return Page();
    }

    [BindProperty]
    public Event Event { get; set; } = default!;

    [BindProperty]
    public TicketType TicketType { get; set; } = new();

    // To protect from overposting attacks, see https://aka.ms/RazorPagesCRUD.
    public async Task<IActionResult> OnPostAsync()
    {
        if (User.Identity?.Name is not string userName)
        {
            return Challenge();
        }

        Event.Id = 0;
        Event.EventCreated = DateTime.Now;
        Event.CreatedBy = userName;
        Event.Owner = _context.Users.FirstOrDefault(u => u.UserName == userName);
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

        _context.Events.Add(Event);

        // Save the prices with the new event and entity framework will save the EventID
        TicketType.Id = 0;
        TicketType.Event = Event;
        _context.TicketTypes.Add(TicketType);

        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }

    private void LoadCategories()
    {
        ViewData["Categories"] = new SelectList(_context.Categories
            .OrderBy(c => c.Name), "Id", "Name");
        ViewData["Photos"] = new SelectList(_context.Photos
            .OrderBy(p => p.Name), "Id", "Name");
    }
}
