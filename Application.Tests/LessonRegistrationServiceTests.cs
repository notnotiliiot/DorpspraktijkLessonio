using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;
using Moq;
using Application.Services.Lessons;
using Application.Abstractions;
using Application.Dtos;
using Application.Exceptions;
using DorpspraktijkLessonio.Domain.Enums;
using Application.Services.MembershipCards;

public class LessonRegistrationServiceTests
{
    private readonly Mock<ILessonRegistrationRepository> _registrationRepo = new();
    private readonly Mock<ILessonRepository> _lessonRepo = new();
    private readonly Mock<ICreditTransactionService> _creditService = new();
    private readonly Mock<IMembershipCardService> _membershipCardService = new();

    private LessonRegistrationService CreateService() => new(
        _registrationRepo.Object,
        _lessonRepo.Object,
        _creditService.Object,
        _membershipCardService.Object
    );

    [Fact]
    public async Task RegisterForLessonAsync_Valid_Succeeds()
    {
        var lessonId = Guid.NewGuid();
        var clientId = Guid.NewGuid();
        var membershipCardId = Guid.NewGuid();
        var lesson = new LessonDto(lessonId, "Test", null, DateTime.UtcNow.AddDays(1), DateTime.UtcNow.AddDays(1).AddHours(1), 5, 10, LessonStatus.Open, Guid.NewGuid());
        _lessonRepo.Setup(x => x.GetByIdAsync(lessonId)).ReturnsAsync(lesson);
        _registrationRepo.Setup(x => x.GetByLessonIdAsync(lessonId)).ReturnsAsync(new List<LessonRegistrationDto>());
        _creditService.Setup(x => x.GetClientBalanceAsync(clientId)).ReturnsAsync(10);
        _membershipCardService.Setup(x => x.UseCreditAsync(membershipCardId)).Returns(Task.CompletedTask);
        _registrationRepo.Setup(x => x.AddAsync(It.IsAny<LessonRegistrationDto>())).Returns(Task.CompletedTask);
        _creditService.Setup(x => x.CreateReservationAsync(clientId, It.IsAny<Guid>(), lesson.PriceInCredits)).Returns(Task.CompletedTask);

        var service = CreateService();
        await service.RegisterForLessonAsync(clientId, lessonId, membershipCardId);
    }

    [Fact]
    public async Task RegisterForLessonAsync_LessonFull_Throws()
    {
        var lessonId = Guid.NewGuid();
        var clientId = Guid.NewGuid();
        var membershipCardId = Guid.NewGuid();
        var lesson = new LessonDto(lessonId, "Test", null, DateTime.UtcNow.AddDays(1), DateTime.UtcNow.AddDays(1).AddHours(1), 5, 1, LessonStatus.Open, Guid.NewGuid());
        _lessonRepo.Setup(x => x.GetByIdAsync(lessonId)).ReturnsAsync(lesson);
        _registrationRepo.Setup(x => x.GetByLessonIdAsync(lessonId)).ReturnsAsync(new List<LessonRegistrationDto> { new(Guid.NewGuid(), lessonId, Guid.NewGuid(), membershipCardId, DateTime.UtcNow, RegistrationStatus.Registered, null, null, 5) });

        var service = CreateService();
        await Assert.ThrowsAsync<BusinessRuleException>(() => service.RegisterForLessonAsync(clientId, lessonId, membershipCardId));
    }

    [Fact]
    public async Task ConfirmAttendanceAsync_InvalidStatus_Throws()
    {
        var regId = Guid.NewGuid();
        var registration = new LessonRegistrationDto(regId, Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), DateTime.UtcNow, RegistrationStatus.Confirmed, null, null, 5);
        _registrationRepo.Setup(x => x.GetByIdAsync(regId)).ReturnsAsync(registration);
        var service = CreateService();
        await Assert.ThrowsAsync<BusinessRuleException>(() => service.ConfirmAttendanceAsync(regId, Guid.NewGuid()));
    }

    [Fact]
    public async Task CancelRegistrationAsync_TooLate_Throws()
    {
        var regId = Guid.NewGuid();
        var clientId = Guid.NewGuid();
        var lessonId = Guid.NewGuid();
        var registration = new LessonRegistrationDto(regId, lessonId, clientId, Guid.NewGuid(), DateTime.UtcNow, RegistrationStatus.Registered, null, null, 5);
        var lesson = new LessonDto(lessonId, "Test", null, DateTime.UtcNow.AddHours(1), DateTime.UtcNow.AddHours(2), 5, 10, LessonStatus.Open, Guid.NewGuid());
        _registrationRepo.Setup(x => x.GetByIdAsync(regId)).ReturnsAsync(registration);
        _lessonRepo.Setup(x => x.GetByIdAsync(lessonId)).ReturnsAsync(lesson);
        var service = CreateService();
        await Assert.ThrowsAsync<BusinessRuleException>(() => service.CancelRegistrationAsync(regId, clientId));
    }
}
