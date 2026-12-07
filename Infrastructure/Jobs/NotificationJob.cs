using Quartz;

namespace Infrastructure.Jobs;

public class NotificationJob : IJob
{
    ValueTask IJob.Execute(IJobExecutionContext context, CancellationToken cancellationToken)
    {
        Console.WriteLine("Notification job is working!");

        return ValueTask.CompletedTask;
    }

}