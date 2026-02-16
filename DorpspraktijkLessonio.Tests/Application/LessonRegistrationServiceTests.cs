using Xunit;
using Moq;
using FluentAssertions;
using Application.Services.Lessons;
using Application.Abstractions;
using Application.Dtos;
using Application.Services.MembershipCards;
using Application.Exceptions;
using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using DorpspraktijkLessonio.Domain.Enums;

namespace DorpspraktijkLessonio.Tests.Application;

public class LessonRegistrationServiceTests
{
    [Fact]
    public async Task RegisterForLessonAsync_Should_Throw_When_Lesson_Is_Full()
    {
        // Arrange
        var regRepo = new Mock<ILessonRegistrationRepository>();
        var lessonRepo = new Mock<ILessonRepository>();
        var creditService = new Mock<ICreditTransactionService>();
        var cardService = new Mock<IMembershipCardService>();
        var emailService = new Mock<IEmailService>();
        var lessonId = Guid.NewGuid();
        var clientId = Guid.NewGuid();
        var membershipCardId = Guid.NewGuid();
        lessonRepo.Setup(x => x.GetByIdAsync(lessonId)).ReturnsAsync(new LessonDto(lessonId, "Test", "Desc", DateTime.Now, DateTime.Now.AddHours(1), 5, 2, LessonStatus.Open, Guid.NewGuid(), 24));
        regRepo.Setup(x => x.GetByLessonIdAsync(lessonId)).ReturnsAsync(new List<LessonRegistrationDto> { new(Guid.NewGuid(), lessonId, clientId, membershipCardId, DateTime.Now, RegistrationStatus.Registered, null, null, 5), new(Guid.NewGuid(), lessonId, clientId, membershipCardId, DateTime.Now, RegistrationStatus.Registered, null, null, 5) });
        var service = new LessonRegistrationService(regRepo.Object, lessonRepo.Object, creditService.Object, cardService.Object, emailService.Object);

        // Act
        Func<Task> act = async () => await service.RegisterForLessonAsync(clientId, lessonId, membershipCardId);

        // Assert
        await act.Should().ThrowAsync<BusinessRuleException>().WithMessage("Lesson is full");
    }
}
