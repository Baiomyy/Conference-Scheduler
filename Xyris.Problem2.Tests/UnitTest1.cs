using Moq;
using Xyris.Problem2.Application.Interfaces.RepositoriesInterfaces;
using Xyris.Problem2.Application.Services;
using Xyris.Problem2.Domain.Entities;
using Xunit;
using System.Collections.Generic;

namespace Xyris.Problem2.Tests;

public class SchedulerServiceTests
{
    [Fact]
    public void GenerateSchedule_ReturnsScheduleWithTracks()
    {
        // Arrange
        var mockRepo = new Mock<ISessionRepository>();
        mockRepo.Setup(r => r.GetSessions()).Returns(new List<Session>
        {
            new Session("Session 1", 60),
            new Session("Session 2", 45),
            new Session("Session 3", 30)
        });
        var service = new SchedulerService(mockRepo.Object);

        // Act
        var schedule = service.GenerateSchedule();

        // Assert
        Assert.NotNull(schedule);
        Assert.NotEmpty(schedule.Tracks);
        Assert.All(schedule.Tracks, t => Assert.NotEmpty(t.Sessions));
    }
}
