using System.ComponentModel.DataAnnotations;

namespace LaxmiPolyadditives.Models;

public class Enquiry
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Please enter your name.")]
    [StringLength(80)]
    public string Name { get; set; } = "";

    [StringLength(120)]
    [Display(Name = "Company")]
    public string? Company { get; set; }

    [Required(ErrorMessage = "Please enter your email.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    [StringLength(120)]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Please enter your phone number.")]
    [RegularExpression(@"^[0-9+\-\s()]{7,20}$", ErrorMessage = "Please enter a valid phone number.")]
    public string Phone { get; set; } = "";

    [Display(Name = "Product of interest")]
    public string? ProductSlug { get; set; }

    [Required(ErrorMessage = "Please tell us about your requirement.")]
    [StringLength(1500, MinimumLength = 10, ErrorMessage = "Please write at least 10 characters.")]
    public string Message { get; set; } = "";

    public DateTime ReceivedAt { get; set; }
}
