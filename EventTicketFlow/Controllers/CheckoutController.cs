using EventTicketFlow.Data;
using EventTicketFlow.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventTicketFlow.Controllers

{
    public class CheckoutController : Controller
    {
        private readonly AppDbContext _context;

        public CheckoutController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> Index(int eventId, int quantity, bool isVip, bool isFastTrack, string? DiscountCode)
        {
            var ticketType = await _context.TicketTypes.SingleAsync(e => e.EventId == eventId);

            decimal totalCost = ticketType.GeneralPrice;

            if (isVip)
            {
                totalCost += ticketType.VipPrice;
            }

            if (isFastTrack)
            {
                totalCost += ticketType.FastTrackPrice;
            }

            totalCost *= quantity;

            var checkout = new CheckoutViewModel
            {
                EventId = eventId,
                TicketTypeId = ticketType.Id,
                Quantity = quantity,
                IsVip = isVip,
                IsFastTrack = isFastTrack,
                TotalCost = totalCost
            };

            return View(checkout);
        }
    }
}
