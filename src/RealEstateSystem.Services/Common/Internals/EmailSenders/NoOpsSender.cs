using System.Threading.Tasks;
using Essentials.Results;
using Microsoft.Extensions.Logging;
using RealEstateSystem.Services.Common.Contracts;
using RealEstateSystem.Services.Common.Models;

namespace RealEstateSystem.Services.Common.Internals.EmailSenders;

public class NoOpsSender : IEmailSender
{
    private readonly ILogger<NoOpsSender> logger;

    public NoOpsSender(ILogger<NoOpsSender> logger)
    {
        this.logger = logger;
    }

    public Task<StandardResult> SendEmailAsync(EmailModel model)
    {
        this.logger.LogDebug("Sending email via NoOps");
        this.logger.LogDebug($"Recipient: {model.Email}");
        this.logger.LogDebug($"Subject: {model.Subject}");
        this.logger.LogDebug($"Message: {model.Message}");

        return Task.FromResult(StandardResult.SuccessfulResult());
    }
}