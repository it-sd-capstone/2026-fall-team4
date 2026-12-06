using System.ComponentModel.DataAnnotations;

namespace EventTicketFlow.Models
{
    public class Photo
    {
        [Key]
        public int Id { get; set; }

        // The name of the photo to choose from
        [Required]
        [StringLength(100)]
        [Display(Name = "Photo")]
        public string Name { get; set; } = string.Empty;

        // The file inside wwwroot/images/events
        [Required]
        [StringLength(200)]
        [Display(Name = "File Name")]
        public string FileName { get; set; } = string.Empty;
    }
}