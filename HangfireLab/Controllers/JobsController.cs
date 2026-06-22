using Hangfire;
using HangfireLab.Services;
using Microsoft.AspNetCore.Mvc;

namespace HangfireLab.Controllers;

[Route("api/jobs")]
[ApiController]
public class JobsController : ControllerBase
{
    private readonly IBackgroundJobClient _backgroundJobClient;
    private readonly IRecurringJobManager _recurringJobManager;

    public JobsController(
        IBackgroundJobClient backgroundJobClient,
        IRecurringJobManager recurringJobManager)
    {
        _backgroundJobClient = backgroundJobClient;
        _recurringJobManager = recurringJobManager;
    }

    [HttpPost("welcome-email")]
    public IActionResult SendWelcomeEmail(string email)
    {
        // Fire-and-forget job: Kuyruğa eklenir ve uygun olan ilk anda çalışır.
        _backgroundJobClient.Enqueue<EmailService>(
            emailService => emailService.SendWelcomeEmailAsync(email));

        return Ok("Welcome email job has been queued.");
    }


    [HttpPost("reminder-email")]
    public IActionResult SendReminderEmail(string email)
    {
        // Delayed job: Hemen çalışmaz, 1 dakika sonra çalışır.
        _backgroundJobClient.Schedule<EmailService>(
            emailService => emailService.SendReminderEmailAsync(email),
            TimeSpan.FromMinutes(1));

        return Ok("Reminder email job has been scheduled.");
    }


    [HttpPost("start-report-job")]
    public IActionResult StartReportJob()
    {
        // Recurring job: Bu job her dakika otomatik çalışır.
        // Gerçek projede genelde Cron.Daily(), Cron.Hourly() gibi kullanılır.
        _recurringJobManager.AddOrUpdate<ReportService>(
            "minute-report-job",
            reportService => reportService.GenerateReportAsync(),
            Cron.Minutely());

        return Ok("Recurring report job has been started.");
    }


    [HttpPost("stop-report-job")]
    public IActionResult StopReportJob()
    {
        // Recurring job'ı id üzerinden kaldırıyoruz.
        _recurringJobManager.RemoveIfExists("minute-report-job");

        return Ok("Recurring report job has been stopped.");
    }


    [HttpPost("failing-job")]
    public IActionResult StartFailingJob()
    {
        // Bu job bilerek hata alacak.
        _backgroundJobClient.Enqueue<FailingJobService>(
            failingJobService => failingJobService.AlwaysFailAsync());

        return Ok("Failing job has been queued.");
    }
}