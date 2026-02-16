using Xunit;
using FluentAssertions;

namespace DorpspraktijkLessonio.Tests.Domain;

public class DomainModelTests
{
    [Fact]
    public void Example_Domain_Model_Should_Be_Valid()
    {
        // Arrange
        var name = "Test Name";
        // Act
        // (Imagine a domain model or value object here)
        // Assert
        name.Should().NotBeNullOrWhiteSpace();
    }
}
