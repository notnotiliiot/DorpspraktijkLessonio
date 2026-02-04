using Application.Abstractions;
using Application.Dtos;
using DorpspraktijkLessonio.Domain.Enums;

namespace Application.Services.Credits;

public class CreditTransactionService : ICreditTransactionService
{
    private readonly ICreditTransactionRepository _repository;

    public CreditTransactionService(ICreditTransactionRepository repository)
    {
        _repository = repository;
    }

    public async Task<int> GetClientBalanceAsync(Guid clientId)
    {
        var transactions = await _repository.GetByClientIdAsync(clientId);
        return transactions.Sum(t => t.Amount);
    }

    public Task<IReadOnlyCollection<CreditTransactionDto>> GetClientTransactionsAsync(Guid clientId)
        => _repository.GetByClientIdAsync(clientId);

    public async Task CreateReservationAsync(Guid clientId, Guid lessonRegistrationId, int amount)
    {
        var balance = await GetClientBalanceAsync(clientId);
        if (balance < amount)
            throw new Exception("Insufficient credits");

        var transaction = new CreditTransactionDto(
            Guid.NewGuid(),
            clientId,
            -amount,
            TransactionType.Reservation,
            $"Reserved for lesson",
            DateTime.UtcNow,
            lessonRegistrationId,
            null
        );
        await _repository.AddAsync(transaction);
    }

    public async Task ConvertReservationToDeductionAsync(Guid lessonRegistrationId)
    {
        // Not implemented: would update reservation to deduction
        // For now, just add a deduction transaction
        // In a real implementation, update the reservation record
        // and add a deduction if needed
        // This is a placeholder
        await Task.CompletedTask;
    }

    public async Task CancelReservationAsync(Guid lessonRegistrationId)
    {
        // Not implemented: would remove or revert reservation
        // This is a placeholder
        await Task.CompletedTask;
    }
}
