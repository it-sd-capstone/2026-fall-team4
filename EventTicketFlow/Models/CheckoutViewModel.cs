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
        public string Zip { get; set; } = string.Empty;
        [Required]
        [Phone]
        [Display(Name = "Phone Number")]
        public string PhoneNumber { get; set; } = string.Empty;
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
        public string RecaptchaSiteKey { get; set; } = string.Empty;
    }
}
