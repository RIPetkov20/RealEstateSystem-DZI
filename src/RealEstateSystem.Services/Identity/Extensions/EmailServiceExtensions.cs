using System.Threading.Tasks;
using Essentials.Results;
using RealEstateSystem.Services.Common.Constants;
using RealEstateSystem.Services.Common.Contracts;
using RealEstateSystem.Services.Common.Models;

namespace RealEstateSystem.Services.Identity.Extensions;

public static class EmailServiceExtensions
{
    public static async Task<StandardResult> SendResetPasswordEmailAsync(
        this IEmailService emailService,
        string email,
        string token)
    {
        return await emailService.SendEmailAsync(
            new EmailModel
            {
                Email = email,
                Subject = RealEstateSystem.Common.T.ResetPasswordTitle,
                Message = string.Format($"{RealEstateSystem.Common.Emails.ResetPassword} ", token),
            },
            EmailSenderStrategies.SendGrid);
    }
}