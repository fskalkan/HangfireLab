using Hangfire;

namespace HangfireLab.Services;

public class FailingJobService
{
    [AutomaticRetry(Attempts = 3)]
    public Task AlwaysFailAsync()
    {
        // Hangfire'ın retry ve failed job mantığını görmek için ekledim.
        Console.WriteLine($"Failing job started - {DateTime.Now}");

        throw new Exception("Test amaçlı hata fırlatıldı.");
    }
}