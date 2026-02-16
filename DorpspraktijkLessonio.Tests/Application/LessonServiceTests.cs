using Xunit;
using Moq;
using FluentAssertions;
using Application.Services.Lessons;
using Application.Abstractions;
using Application.Dtos;
using System;
using System.Threading.Tasks;

namespace DorpspraktijkLessonio.Tests.Application;

public class LessonServiceTests
{
    [Fact]
    public async Task CreateLessonAsync_Should_Return_New_Lesson_Id()
    {
        // Arrange
        var lessonRepo = new Mock<ILessonRepository>();
        var regRepo = new Mock<ILessonRegistrationRepository>();
        var service = new LessonService(lessonRepo.Object, regRepo.Object);
        var lesson = new LessonDto(Guid.NewGuid(), "Test", "Desc", DateTime.Now, DateTime.Now.AddHours(1), 5, 10, DorpspraktijkLessonio.Domain.Enums.LessonStatus.Open, Guid.NewGuid(), 24);

        // Act
        var result = await service.CreateLessonAsync(lesson);

        // Assert
        result.Should().Be(lesson.Id);
    }
}
