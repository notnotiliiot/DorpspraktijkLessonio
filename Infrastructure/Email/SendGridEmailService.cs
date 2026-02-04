using Application.Abstractions;
using SendGrid;
using SendGrid.Helpers.Mail;
using Microsoft.Extensions.Configuration;
using System.Threading.Tasks;

namespace Infrastructure.Email;

public class SendGridEmailService : IEmailService
{
    private readonly IConfiguration _config;
    private readonly string _apiKey;
    private readonly string _fromEmail;
    private readonly string _fromName;

    public SendGridEmailService(IConfiguration config)
    {
        _config = config;
        _apiKey = _config["SendGrid:ApiKey"] ?? string.Empty;
        _fromEmail = _config["SendGrid:FromEmail"] ?? "noreply@lessonio.com";
        _fromName = _config["SendGrid:FromName"] ?? "Lessonio";
    }

    public async Task SendRegistrationConfirmationAsync(string email, string lessonTitle)
    {
        var subject = "Registration Confirmation";
        var body = $"You are registered for lesson: {lessonTitle}";
        await SendEmailAsync(email, subject, body);
    }

    public async Task SendLessonReminderAsync(string email, string lessonTitle)
    {
        var subject = "Lesson Reminder";
        var body = $"Reminder: Your lesson '{lessonTitle}' is coming up soon.";
        await SendEmailAsync(email, subject, body);
    }

    public async Task SendPaymentConfirmationAsync(string email, int credits, decimal amount)
    {
        var subject = "Payment Confirmation";
        var body = $"Your payment of {amount:C} for {credits} credits was successful.";
        await SendEmailAsync(email, subject, body);
    }

    private async Task SendEmailAsync(string toEmail, string subject, string body)
    {
        var client = new SendGridClient(_apiKey);
        var from = new EmailAddress(_fromEmail, _fromName);
        var to = new EmailAddress(toEmail);
        var msg = MailHelper.CreateSingleEmail(from, to, subject, body, body);
        await client.SendEmailAsync(msg);
    }
}
