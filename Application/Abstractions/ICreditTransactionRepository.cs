using Application.Dtos;
using DorpspraktijkLessonio.Domain.Enums;

namespace Application.Abstractions;

public interface ICreditTransactionRepository
{
    Task<IReadOnlyCollection<CreditTransactionDto>> GetByClientIdAsync(Guid clientId);
    Task AddAsync(CreditTransactionDto transaction);
    // Add more methods as needed
}
