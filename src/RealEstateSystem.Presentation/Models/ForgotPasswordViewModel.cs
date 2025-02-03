using System.ComponentModel.DataAnnotations;

namespace RealEstateSystem.Presentation.Models;

public class ForgotPasswordViewModel
{
    [Required(
        ErrorMessageResourceType = typeof(Common.T),
        ErrorMessageResourceName = "EmailIsRequiredErrorMessage")]
    [EmailAddress(
        ErrorMessageResourceType = typeof(Common.T),
        ErrorMessageResourceName = "EmailIsRequiredErrorMessage")]
    public string? Email { get; set; }
}