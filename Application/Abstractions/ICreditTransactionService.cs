using Application.Dtos;
using DorpspraktijkLessonio.Domain.Enums;

namespace Application.Abstractions;

public interface ICreditTransactionService
{
    Task<int> GetClientBalanceAsync(Guid clientId);
    Task<IReadOnlyCollection<CreditTransactionDto>> GetClientTransactionsAsync(Guid clientId);
    Task CreateReservationAsync(Guid clientId, Guid lessonRegistrationId, int amount);
    Task ConvertReservationToDeductionAsync(Guid lessonRegistrationId);
    Task CancelReservationAsync(Guid lessonRegistrationId);
}
