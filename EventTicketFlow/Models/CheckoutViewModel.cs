using System.ComponentModel.DataAnnotations;
namespace EventTicketFlow.Models
{
        public class CheckoutViewModel
        {
                // Ticket Information
                [Required]
                public int EventId { get; set; }
                [Required]
                public int TicketTypeId { get; set; }
                [Required]
                public int Quantity { get; set; }
                [Required]
                public bool IsVip { get; set; }
                [Required]
                public bool IsFastTrack { get; set; }
                [Required]
                public decimal TotalCost { get; set; }
                public string EventName { get; set; } = string.Empty;

                // Customer Information

                [Required]
                [Display(Name = "First Name")]
                public string FirstName { get; set; } = string.Empty;
                [Required]
                [Display(Name = "Last Name")]
                public string LastName { get; set; } = string.Empty;
                [Required]
                public string Address { get; set; } = string.Empty;
                [Required]
                public string City { get; set; } = string.Empty;
                [Required]
                public string State { get; set; } = string.Empty;
                [Required]
                [Display(Name = "ZIP Code")]
                [RegularExpression(@"^\d{5}(-\d{4})?$", ErrorMessage = "Please enter a valid 5-digit or 9-digit ZIP code (e.g., 54701 or 54701-1234).")]
                public string Zip { get; set; } = string.Empty;
                [Phone(ErrorMessage = "Please enter a valid phone number.")]
                [RegularExpression(@"^(?:\+?1[-.\s]?)?\(?\d{3}\)?[-.\s]?\d{3}[-.\s]?\d{4}$", ErrorMessage = "Enter a valid US phone number.")]
                [Display(Name = "Phone Number")]
                public string? PhoneNumber { get; set; }
                [Required]
                [EmailAddress]
                public string Email { get; set; } = string.Empty;

                // Payment Information

        [Required]
        [CreditCard]
        [Display(Name = "Card Number")]
        public string CardNumber { get; set; } = string.Empty;
        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Expiration Date")]
        public DateTime ExpirationDate { get; set; }
        [Required]
        public string CVV { get; set; } = string.Empty;
        [Display(Name = "Discount Code")]
        public string DiscountCode {  get; set; } = string.Empty;

        // Recaptcha info
        public string RecaptchaSiteKey { get; set; } = string.Empty;
    }
}
