using System.ComponentModel.DataAnnotations;

namespace Portfolio.Web.Models;

public class MessageInput
{
    [Required(ErrorMessage = "Enter your name."), StringLength(100)]
    [RegularExpression(@"^[^\p{Cc}]+$", ErrorMessage = "The name contains characters that are not allowed.")]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "Enter your email, so I can answer."), StringLength(254)]
    [EmailAddress(ErrorMessage = "Enter a valid email address, like name@example.com.")]
    [RegularExpression(@"^[^\s,;<>]+$", ErrorMessage = "Enter one email address without spaces.")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Write a message.")]
    [StringLength(5000, MinimumLength = 10, ErrorMessage = "Write between 10 and 5,000 characters.")]
    public string Body { get; set; } = "";

    public string? Website { get; set; }
}

public class ViewInput
{
    [Required, StringLength(120)]
    public string Path { get; set; } = "";
}
