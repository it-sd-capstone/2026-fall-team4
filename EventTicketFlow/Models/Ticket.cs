using System.ComponentModel.DataAnnotations;

namespace EventTicketFlow.Models
{
    public class TicketType
    {
        [Key]
        public int Id { get; set; }
        public int EventId { get; set; }
        public Event? Event { get; set; }
        [Display(Name = "General Price")]
        [Range(0.0, 10000.0, ErrorMessage = "Enter a price from $0 to $10,000.")]
        public decimal GeneralPrice { get; set; }
        [Display(Name = "VIP Price")]
        [Range(0.0, 10000.0, ErrorMessage = "Enter a price from $0 to $10,000.")]
        public decimal VipPrice { get; set; }
        [Display(Name = "Fast Track Price")]
        [Range(0.0, 10000.0, ErrorMessage = "Enter a price from $0 to $10,000.")]
        public decimal FastTrackPrice { get; set; }

    }
}