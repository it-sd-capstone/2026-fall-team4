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
        private readonly DiscountService _discountService;
        private readonly NotificationEmailService _notificationEmailService;

        public CheckoutController(AppDbContext context, UserManager<ApplicationUser> userManager, DiscountService discountService, NotificationEmailService notificationEmailService)
        {
            _context = context;
            _userManager = userManager;
            _discountService = discountService;
            _notificationEmailService = notificationEmailService;
        }


        // Bring in information from Event details into order checkout screen and add up totals
        [HttpPost]
        public async Task<IActionResult> Index(int eventId, int quantity, bool isVip, bool isFastTrack, string? discountCode)
        {
            var ticketType = await _context.TicketTypes.SingleAsync(e => e.EventId == eventId);
            var eventInfo = await _context.Events.SingleAsync(e => e.Id == eventId);

            decimal totalCost = ticketType.GeneralPrice;

            // Calculate total cost
            if (isVip)
            {
                totalCost += ticketType.VipPrice;
            }

            if (isFastTrack)
            {
                totalCost += ticketType.FastTrackPrice;
            }

            totalCost *= quantity;

            // check if discount code exists
            if (!string.IsNullOrWhiteSpace(discountCode))
            {
                var discountResult = _discountService.CheckCode(discountCode);

                // if code is valid adjust total cost
                if (discountResult.IsValid)
                {
                    totalCost = DiscountService.ApplyDiscount(totalCost, discountResult.PercentOff);
                }
            }
            // Get current logged in user
            var applicationUser = await _userManager.GetUserAsync(User);
           
            // Create customer variable placeholder
            Customer? customer = null;

            // If application user is logged in and has an email assigned
            if (applicationUser != null && !string.IsNullOrEmpty(applicationUser.Email))
            {
                customer = await _context.Customers.FirstOrDefaultAsync(c => c.Email == applicationUser.Email);
            }

            // Populate event information into checkout variable
            var checkout = new CheckoutViewModel
            {
                EventId = eventId,
                TicketTypeId = ticketType.Id,
                Quantity = quantity,
                IsVip = isVip,
                IsFastTrack = isFastTrack,
                TotalCost = totalCost,
                EventName = eventInfo.EventName,
                DiscountCode = discountCode ?? string.Empty,
                RecaptchaSiteKey = Environment.GetEnvironmentVariable("RECAPTCHA_SITE_KEY") ?? "",
                ExpirationDate = DateTime.Now,

                // If user logged in has existing customer data, populate it into the model otherwise leave the fields blank
                FirstName = customer?.FirstName ?? "",
                LastName = customer?.LastName ?? "",
                Address = customer?.Address ?? "",
                City = customer?.City ?? "",
                State = customer?.State ?? "",
                Zip = customer?.Zip ?? "",

                // Use email and phone number from logged in application user
                Email = applicationUser?.Email ?? User.Identity?.Name ?? "",
                PhoneNumber = applicationUser?.PhoneNumber ?? ""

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
                ModelState.AddModelError(nameof(model.RecaptchaResponse), "Please complete the reCAPTCHA verification.");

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
                // Collect customer information
                customer = new Customer
                {
                    FirstName = model.FirstName.Trim(),
                    LastName = model.LastName.Trim(),
                    Address = model.Address.Trim(),
                    City = model.City.Trim(),
                    State = model.State.Trim(),
                    Zip = model.Zip.Trim(),
                    PhoneNumber = model.PhoneNumber?.Trim() ?? string.Empty,
                    Email = model.Email.Trim(),
                    CheckinUuid = Guid.NewGuid()
                };

                // Create customer if doesn't exist and save
                _context.Customers.Add(customer);
                await _context.SaveChangesAsync();
            }
            else
            {
                // If customer exists, update current information from current order
                customer.FirstName = model.FirstName;
                customer.LastName = model.LastName;
                customer.Address = model.Address;
                customer.City = model.City;
                customer.State = model.State;
                customer.Zip = model.Zip;
                customer.PhoneNumber = model.PhoneNumber ?? string.Empty;
                customer.Email = model.Email;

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
                CheckinUUID = Guid.NewGuid()
            };

            // Get UUID for purchased ticket and add to view model for confirmation page
            model.ticketUUID = purchasedTicket.CheckinUUID;

            // Create ticket record and save changes
            _context.PurchasedTickets.Add(purchasedTicket);
            await _context.SaveChangesAsync();



            // Gather information for completed purchase for email
            await _context.Entry(purchasedTicket)
                .Reference(t => t.TicketType)
                .LoadAsync();

            await _context.Entry(purchasedTicket.TicketType)
                .Reference(t => t.Event)
                .LoadAsync();

            // Send confirmation email with purchase details
            await _notificationEmailService.SendPurchaseEmailAsync(customer.Email, purchasedTicket);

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
