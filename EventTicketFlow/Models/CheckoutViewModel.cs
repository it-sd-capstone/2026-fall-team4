using System.ComponentModel.DataAnnotations;
namespace EventTicketFlow.Models
{
    public class CheckoutViewModel
    {
        // Ticket Information

        public int EventId { get; set; }
        public int TicketTypeId { get; set; }
        public int Quantity { get; set; }
        public bool IsVip { get; set; }
        public bool IsFastTrack { get; set; }
        public decimal TotalCost { get; set; }

        // Customer Information

        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string Zip { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        // Payment Information

        public string CardNumber { get; set; } = string.Empty;
        public string ExpirationDate { get; set; } = string.Empty;
        public string CVV { get; set; } = string.Empty;
        public string DiscountCode {  get; set; } = string.Empty;
    }
}
