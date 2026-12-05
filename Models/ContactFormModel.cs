using System.ComponentModel.DataAnnotations;

public class ContactForm
{
    [Required(ErrorMessage = "Enter your full name.")]
    [Display(Name = "Full name")]
    public string? FullName { get; set; }

    [Required(ErrorMessage = "Enter your email address.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    [Display(Name = "Email address")]
    public string? Email { get; set; }
}