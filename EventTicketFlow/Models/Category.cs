using System.ComponentModel.DataAnnotations;

namespace EventTicketFlow.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "Category")]
        public string Name { get; set; } = string.Empty;
    }
}