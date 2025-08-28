using Xunit;
using Xyris.Problem2.Domain.Entities;
using System;

namespace Xyris.Problem2.Tests;

public class ScheduledSessionTests
{
    [Fact]
    public void ScheduledSession_Constructor_SetsProperties()
    {
        // Arrange
        var session = new Session("Test Session", 30);
        var startTime = new TimeSpan(10, 0, 0);

        // Act
        var scheduledSession = new ScheduledSession(session, startTime);

        // Assert
        Assert.Equal(session, scheduledSession.Session);
        Assert.Equal(startTime, scheduledSession.StartTime);
    }
} 