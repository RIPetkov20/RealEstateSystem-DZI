using System.Threading.Tasks;
using Essentials.Results;
using RealEstateSystem.Services.Common.Models;

namespace RealEstateSystem.Services.Common.Contracts;

public interface IEmailService
{
    Task<StandardResult> SendEmailAsync(EmailModel model, string senderStrategy);
}