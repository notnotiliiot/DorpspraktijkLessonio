using Application.Abstractions;
using Application.Dtos;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using DorpspraktijkLessonio.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Repositories.Credits;

public class CreditTransactionRepository : ICreditTransactionRepository
{
    private readonly LessonioDbContext _context;

    public CreditTransactionRepository(LessonioDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(CreditTransactionDto transaction)
    {
        var entity = new CreditTransaction
        {
            Id = transaction.Id,
            ClientId = transaction.ClientId,
            Amount = transaction.Amount,
            Type = transaction.Type,
            Description = transaction.Description,
            CreatedAt = transaction.CreatedAt,
            RelatedLessonRegistrationId = transaction.RelatedLessonRegistrationId,
            PaymentReference = transaction.PaymentReference
        };
        _context.CreditTransactions.Add(entity);
        await _context.SaveChangesAsync();
    }

    public async Task<CreditTransactionDto?> GetByIdAsync(Guid id)
    {
        var entity = await _context.CreditTransactions.FindAsync(id);
        if (entity == null) return null;
        return new CreditTransactionDto(
            entity.Id,
            entity.ClientId,
            entity.Amount,
            entity.Type,
            entity.Description,
            entity.CreatedAt,
            entity.RelatedLessonRegistrationId,
            entity.PaymentReference
        );
    }

    public async Task<IReadOnlyCollection<CreditTransactionDto>> GetByClientIdAsync(Guid clientId)
    {
        return await _context.CreditTransactions
            .Where(t => t.ClientId == clientId)
            .Select(entity => new CreditTransactionDto(
                entity.Id,
                entity.ClientId,
                entity.Amount,
                entity.Type,
                entity.Description,
                entity.CreatedAt,
                entity.RelatedLessonRegistrationId,
                entity.PaymentReference
            )).ToListAsync();
    }
}
