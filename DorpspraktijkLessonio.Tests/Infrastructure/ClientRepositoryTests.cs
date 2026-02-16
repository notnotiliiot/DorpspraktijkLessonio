using Xunit;
using FluentAssertions;
using Infrastructure.Persistence;
using Infrastructure.Repositories.Clients;
using Application.Dtos;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;

namespace DorpspraktijkLessonio.Tests.Infrastructure;

public class ClientRepositoryTests
{
    private LessonioDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<LessonioDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new LessonioDbContext(options);
    }

    [Fact]
    public async Task Add_And_Get_Client_Works()
    {
        var context = CreateDbContext();
        var repo = new ClientRepository(context);
        var client = new ClientDto(Guid.NewGuid(), "Jan", "Doe", "jan@email.com", "+32 470 00 00 00", DateTime.Now);

        await repo.AddAsync(client);
        var fetched = await repo.GetByIdAsync(client.Id);

        fetched.Should().NotBeNull();
        fetched.Email.Should().Be("jan@email.com");
    }
}
