using EventTicketFlow.Data;
using EventTicketFlow.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EventTicketFlow.Services;

namespace EventTicketFlow.Controllers
{
    public class CheckoutController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CheckoutController(AppDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // Bring in information from Event details into order checkout screen and add up totals
        [HttpPost]
        public async Task<IActionResult> Index(int eventId, int quantity, bool isVip, bool isFastTrack, string? discountCode)
        {
            var ticketType = await _context.TicketTypes.SingleAsync(e => e.EventId == eventId);
            var eventInfo = await _context.Events.SingleAsync(e => e.Id == eventId);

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

            // Pre-fill email from the currently logged-in account if available
            var currentUser = await _userManager.GetUserAsync(User);
            var defaultEmail = currentUser?.Email ?? User.Identity?.Name ?? string.Empty;

            var checkout = new CheckoutViewModel
            {
                EventId = eventId,
                TicketTypeId = ticketType.Id,
                Quantity = quantity,
                IsVip = isVip,
                IsFastTrack = isFastTrack,
                TotalCost = totalCost,
                EventName = eventInfo.EventName,
                Email = defaultEmail,
                DiscountCode = discountCode ?? string.Empty,
                RecaptchaSiteKey = Environment.GetEnvironmentVariable("RECAPTCHA_SITE_KEY") ?? ""
            };

            // Get reCAPTCHA site key from .env file
            ViewBag.SiteKey = Environment.GetEnvironmentVariable("RECAPTCHA_SITE_KEY");

            return View(checkout);
        }

        // Verify all fields on checkout screen are valid and place order
        [HttpPost]
        public async Task<IActionResult> PlaceOrder(CheckoutViewModel model)
        {
            // Populate reCAPTCHA site key
            model.RecaptchaSiteKey = Environment.GetEnvironmentVariable("RECAPTCHA_SITE_KEY") ?? "";

            // Check all [Required] attributes
            if (!ModelState.IsValid)
            {
                return View("Index", model);
            }

            // reCAPTCHA validation
            string token = Request.Form["g-recaptcha-response"]!;

            if (string.IsNullOrWhiteSpace(token))
            {
                ModelState.AddModelError(string.Empty, "Please complete the reCAPTCHA verification.");

                return View("Index", model);
            }

            using var client = new HttpClient();

            var secretKey = Environment.GetEnvironmentVariable("RECAPTCHA_SECRET_KEY");

            var response = await client.PostAsync($"https://www.google.com/recaptcha/api/siteverify?secret={secretKey}&response={token}", null);

            var responseString = await response.Content.ReadAsStringAsync();

            if (!responseString.Contains("\"success\": true"))
            {
                ModelState.AddModelError(string.Empty, "reCAPTCHA verification failed.");

                return View("Index", model);
            }

            // Expiration Date Validation
            if (model.ExpirationDate < DateTime.Today)
            {
                ModelState.AddModelError(nameof(model.ExpirationDate), "The card has expired.");
            }

            // CVV code validation
            if (model.CVV.Length < 3 || model.CVV.Length > 4)
            {
                ModelState.AddModelError(nameof(model.CVV), "CVV must be 3 or 4 digits.");
            }

            // If any validation failed, return to checkout page
            if (!ModelState.IsValid)
            {
                return View("Index", model);
            }

            // Look for existing customer by email
            var customer = await _context.Customers.FirstOrDefaultAsync(c => c.Email == model.Email);

            // Create customer if none found
            if (customer == null)
            {
                customer = new Customer
                {
                    FirstName = model.FirstName.Trim(),
                    LastName = model.LastNameTrim(),
                    Address = model.AddressTrim(),
                    City = model.CityTrim(),
                    State = model.StateTrim(),
                    Zip = model.Zip.Trim(),
                    PhoneNumber = model.PhoneNumber?.Trim() ?? string.Empty,
                    Email = model.EmailTrim(),
                    CheckinUuid = Guid.NewGuid()
                };

                _context.Customers.Add(customer);
                await _context.SaveChangesAsync();
            }

            // Create purchased ticket
            var purchasedTicket = new PurchasedTicket
            {
                CustomerId = customer.Id,
                TicketTypeId = model.TicketTypeId,
                Quantity = model.Quantity,
                IsVip = model.IsVip,
                IsFastTrack = model.IsFastTrack,
                TotalCost = model.TotalCost,
                CreatedDate = DateTime.Now,
                CheckinUUID = customer.CheckinUuid
            };

            _context.PurchasedTickets.Add(purchasedTicket);
            await _context.SaveChangesAsync();

            return View("Confirmation", model);
        }

        // Redirect user if Confirmation page is attempted to be accessed directly
        [HttpGet]
        public IActionResult Confirmation()
        {
            return RedirectToAction("Index", "Home");
        }
    }
}
