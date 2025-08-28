using Xunit;
using Xyris.Problem2.Domain.Entities;
using System;

namespace Xyris.Problem2.Tests;

public class TrackTests
{
    [Fact]
    public void Track_Constructor_SetsName()
    {
        // Arrange
        var name = "Track 1";

        // Act
        var track = new Track(name);

        // Assert
        Assert.Equal(name, track.Name);
    }

    [Fact]
    public void AddSession_AddsScheduledSessionToTrack()
    {
        // Arrange
        var track = new Track("Track 1");
        var session = new Session("Test Session", 30);
        var scheduledSession = new ScheduledSession(session, new TimeSpan(9, 0, 0));

        // Act
        track.AddSession(scheduledSession);

        // Assert
        Assert.Single(track.Sessions);
        Assert.Equal(scheduledSession, track.Sessions[0]);
    }

    [Fact]
    public void AddSession_NullScheduledSession_ThrowsArgumentNullException()
    {
        // Arrange
        var track = new Track("Track 1");

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => track.AddSession(null));
    }
} 