using System.Threading.Tasks;
using Essentials.Results;
using RealEstateSystem.Services.Common.Models;

namespace RealEstateSystem.Services.Common.Contracts;

internal interface IEmailSender
{
    Task<StandardResult> SendEmailAsync(EmailModel model);
}