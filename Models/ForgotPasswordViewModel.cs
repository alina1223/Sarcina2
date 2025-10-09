using System.ComponentModel.DataAnnotations;

namespace projectAsp.Models
{
    public class ForgotPasswordViewModel
    {
        [Required(ErrorMessage = "Email-ul este obligatoriu")]
        [EmailAddress(ErrorMessage = "Email-ul nu este valid")]
        public string Email { get; set; } = string.Empty;
    }
}
