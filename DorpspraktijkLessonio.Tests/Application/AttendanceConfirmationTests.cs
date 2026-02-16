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
using DorpspraktijkLessonio.Domain.Enums;

namespace DorpspraktijkLessonio.Tests.Application;

public class AttendanceConfirmationTests
{
    [Fact]
    public async Task ConfirmAttendanceAsync_Should_Throw_If_Registration_Not_Found()
    {
        // Arrange
        var regRepo = new Mock<ILessonRegistrationRepository>();
        var lessonRepo = new Mock<ILessonRepository>();
        var creditService = new Mock<ICreditTransactionService>();
        var cardService = new Mock<IMembershipCardService>();
        var emailService = new Mock<IEmailService>();
        regRepo.Setup(x => x.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((LessonRegistrationDto?)null);
        var service = new LessonRegistrationService(regRepo.Object, lessonRepo.Object, creditService.Object, cardService.Object, emailService.Object);

        // Act
        Func<Task> act = async () => await service.ConfirmAttendanceAsync(Guid.NewGuid(), Guid.NewGuid());

        // Assert
        await act.Should().ThrowAsync<NotFoundException>().WithMessage("Registration not found");
    }
}
