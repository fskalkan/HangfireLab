namespace HangfireLab.Services;

public class ReportService
{
    public Task GenerateReportAsync()
    {
        // Recurring job örneği. Gerçek projede günlük rapor, token temizleme vb. olabilir.
        Console.WriteLine($"Report generated - {DateTime.Now}");

        return Task.CompletedTask;
    }
}