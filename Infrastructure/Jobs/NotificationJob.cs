using System.Threading;
using System.Threading.Tasks;
using Domain.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Quartz;

namespace Infrastructure.Jobs;

public class NotificationJob(IEmailSender emailSender) : IJob
{
    public async ValueTask Execute(IJobExecutionContext context, CancellationToken cancellationToken)
    {
        await emailSender.SendEmailAsync(
            "ismoilsharifzoda37@gmail.com",
            "SomonTj",
            "Салом! Это сообщение от SomonTj.");
    }
}
