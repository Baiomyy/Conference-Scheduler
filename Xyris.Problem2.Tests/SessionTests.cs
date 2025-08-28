using Xunit;
using Xyris.Problem2.Domain.Entities;

namespace Xyris.Problem2.Tests;

public class SessionTests
{
    [Fact]
    public void Session_Constructor_SetsProperties()
    {
        // Arrange
        var title = "Test Session";
        var duration = 45;

        // Act
        var session = new Session(title, duration);

        // Assert
        Assert.Equal(title, session.Title);
        Assert.Equal(duration, session.DurationInMinutes);
    }

    [Fact]
    public void Session_ZeroDuration_AllowsCreation()
    {
        // Arrange
        var title = "Zero Duration";
        var duration = 0;

        // Act
        var session = new Session(title, duration);

        // Assert
        Assert.Equal(0, session.DurationInMinutes);
    }

    [Fact]
    public void Session_EmptyTitle_AllowsCreation()
    {
        // Arrange
        var title = string.Empty;
        var duration = 30;

        // Act
        var session = new Session(title, duration);

        // Assert
        Assert.Equal(string.Empty, session.Title);
    }
} 