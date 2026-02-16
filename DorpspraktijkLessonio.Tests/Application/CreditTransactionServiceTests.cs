using Xunit;
using Moq;
using FluentAssertions;
using Application.Services.Credits;
using Application.Abstractions;
using Application.Dtos;
using System;
using System.Threading.Tasks;

namespace DorpspraktijkLessonio.Tests.Application;

public class CreditTransactionServiceTests
{
    [Fact]
    public async Task GetClientBalanceAsync_Should_Return_Zero_When_No_Transactions()
    {
        // Arrange
        var repo = new Mock<ICreditTransactionRepository>();
        repo.Setup(x => x.GetByClientIdAsync(It.IsAny<Guid>())).ReturnsAsync(new System.Collections.Generic.List<CreditTransactionDto>());
        var service = new CreditTransactionService(repo.Object);

        // Act
        var balance = await service.GetClientBalanceAsync(Guid.NewGuid());

        // Assert
        balance.Should().Be(0);
    }
}
