namespace EventTicketFlow.Models
{
    public class Order
    {
        public int Id { get; set; } 
        public DateTime Date { get; set; }
        public decimal total { get; set; }
        public int? CustomerId { get; set; }
        public Customer? Customer { get; set; }
        public List<PurchasedTicket> Tickets { get; set; } = new();
    }
}
