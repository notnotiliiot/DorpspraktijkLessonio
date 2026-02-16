using Xunit;
using FluentAssertions;
using Infrastructure.Persistence;
using Infrastructure.Repositories.MembershipCards;
using Application.Dtos;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;

namespace DorpspraktijkLessonio.Tests.Infrastructure;

public class MembershipCardRepositoryTests
{
    private LessonioDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<LessonioDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new LessonioDbContext(options);
    }

    [Fact]
    public async Task Add_And_Get_MembershipCard_Works()
    {
        var context = CreateDbContext();
        var repo = new MembershipCardRepository(context);
        var card = new MembershipCardDto(Guid.NewGuid(), Guid.NewGuid(), "10-pack", 10, 10, DateTime.Now, DateTime.Now.AddMonths(1));

        await repo.AddAsync(card);
        var fetched = await repo.GetByIdAsync(card.Id);

        fetched.Should().NotBeNull();
        fetched.Name.Should().Be("10-pack");
    }
}
