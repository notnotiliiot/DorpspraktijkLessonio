using Xunit;
using FluentAssertions;
using Infrastructure.Persistence;
using Application.Dtos;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;
using Infrastructure.Repositories.Credits;
using DorpspraktijkLessonio.Domain.Enums;

namespace DorpspraktijkLessonio.Tests.Infrastructure;

public class CreditTransactionRepositoryTests
{
    private LessonioDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<LessonioDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new LessonioDbContext(options);
    }

    [Fact]
    public async Task Add_And_Get_Transaction_Works()
    {
        var context = CreateDbContext();
        var repo = new CreditTransactionRepository(context);
        var transaction = new CreditTransactionDto(
            Guid.NewGuid(), Guid.NewGuid(), 10, TransactionType.Purchase, "desc", DateTime.Now, null, null);

        await repo.AddAsync(transaction);
        var fetched = await repo.GetByIdAsync(transaction.Id);

        fetched.Should().NotBeNull();
        fetched.Amount.Should().Be(10);
    }
}
