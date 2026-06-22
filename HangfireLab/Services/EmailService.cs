namespace HangfireLab.Services;

public class EmailService
{
    public Task SendWelcomeEmailAsync(string email)
    {
        // Normalde burada gerçek mail gönderme işlemi olurdu.
        Console.WriteLine($"Welcome email sent to {email} - {DateTime.Now}");

        return Task.CompletedTask;
    }

    public Task SendReminderEmailAsync(string email)
    {
        // Delayed job örneği için 1 dakika sonra çalışacak metot.
        Console.WriteLine($"Reminder email sent to {email} - {DateTime.Now}");

        return Task.CompletedTask;
    }
}