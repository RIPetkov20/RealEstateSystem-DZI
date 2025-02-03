using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RealEstateSystem.Services.Common.Constants;
using RealEstateSystem.Services.Common.Contracts;
using RealEstateSystem.Services.Common.Internals;
using RealEstateSystem.Services.Common.Internals.EmailSenders;
using RealEstateSystem.Services.Common.Options;

namespace RealEstateSystem.Services.Common;

public static class DependencyInjection
{
    public static IServiceCollection AddCommonServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<EmailSendGridOptions>(configuration.GetSection("Emails:SendGrid"));
        services.AddKeyedScoped<IEmailSender, SendGridSender>(EmailSenderStrategies.SendGrid);

        services.AddScoped<IEmailService, EmailService>();
        services.AddKeyedScoped<IEmailSender, NoOpsSender>(EmailSenderStrategies.NoOps);

        return services;
    }
}