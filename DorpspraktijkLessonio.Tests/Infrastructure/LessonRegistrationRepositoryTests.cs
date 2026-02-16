using Xunit;
using FluentAssertions;
using Infrastructure.Persistence;
using Infrastructure.Repositories.Lessons;
using Application.Dtos;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;
using DorpspraktijkLessonio.Domain.Enums;
using System.Collections.Generic;

namespace DorpspraktijkLessonio.Tests.Infrastructure;

public class LessonRegistrationRepositoryTests
{
    private LessonioDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<LessonioDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new LessonioDbContext(options);
    }

    [Fact]
    public async Task Add_And_Get_Registration_Works()
    {
        var context = CreateDbContext();
        var repo = new LessonRegistrationRepository(context);
        var registration = new LessonRegistrationDto(
            Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), DateTime.Now, RegistrationStatus.Registered, null, null, 5);

        await repo.AddAsync(registration);
        var fetched = await repo.GetByIdAsync(registration.Id);

        fetched.Should().NotBeNull();
        fetched.Status.Should().Be(RegistrationStatus.Registered);
    }

    [Fact]
    public async Task Update_Registration_Works()
    {
        var context = CreateDbContext();
        var repo = new LessonRegistrationRepository(context);
        var registration = new LessonRegistrationDto(
            Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), DateTime.Now, RegistrationStatus.Registered, null, null, 5);
        await repo.AddAsync(registration);

        var updated = registration with { Status = RegistrationStatus.Confirmed };
        await repo.UpdateAsync(updated);
        var fetched = await repo.GetByIdAsync(registration.Id);

        fetched.Status.Should().Be(RegistrationStatus.Confirmed);
    }
}
