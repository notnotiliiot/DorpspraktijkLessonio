using System.Threading.Tasks;

namespace Application.Abstractions;

public interface IEmailService
{
    Task SendRegistrationConfirmationAsync(string email, string lessonTitle);
    Task SendLessonReminderAsync(string email, string lessonTitle);
    Task SendPaymentConfirmationAsync(string email, int credits, decimal amount);
}
