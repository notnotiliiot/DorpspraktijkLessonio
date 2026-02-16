using Xunit;
using FluentAssertions;
using Infrastructure.Persistence;
using Infrastructure.Repositories.Lessons;
using Application.Dtos;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;
using DorpspraktijkLessonio.Domain.Enums;

namespace DorpspraktijkLessonio.Tests.Infrastructure;

public class LessonRepositoryTests
{
    private LessonioDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<LessonioDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new LessonioDbContext(options);
    }

    [Fact]
    public async Task GetByIdAsync_Returns_Null_If_Not_Found()
    {
        var context = CreateDbContext();
        var repo = new LessonRepository(context);
        var fetched = await repo.GetByIdAsync(Guid.NewGuid());
        fetched.Should().BeNull();
    }
}
