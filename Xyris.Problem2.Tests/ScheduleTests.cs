using Xunit;
using Xyris.Problem2.Domain.Entities;

namespace Xyris.Problem2.Tests;

public class ScheduleTests
{
    [Fact]
    public void AddTrack_AddsTrackToSchedule()
    {
        // Arrange
        var schedule = new Schedule();
        var track = new Track("Track 1");

        // Act
        schedule.AddTrack(track);

        // Assert
        Assert.Single(schedule.Tracks);
        Assert.Equal(track, schedule.Tracks[0]);
    }

    [Fact]
    public void Tracks_InitiallyEmpty()
    {
        // Arrange
        var schedule = new Schedule();

        // Assert
        Assert.Empty(schedule.Tracks);
    }

    [Fact]
    public void AddTrack_NullTrack_ThrowsArgumentNullException()
    {
        // Arrange
        var schedule = new Schedule();

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => schedule.AddTrack(null));
    }
} 