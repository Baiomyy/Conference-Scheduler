using Xunit;
using Xyris.Problem2.Infrastructure.Repositories;
using Xyris.Problem2.Domain.Entities;
using System.Collections.Generic;

namespace Xyris.Problem2.Tests;

public class SessionRepositoryTests
{
    [Fact]
    public void GetSessions_ReturnsListOfSessions()
    {
        // Arrange
        var repo = new SessionRepository();

        // Act
        var sessions = repo.GetSessions();

        // Assert
        Assert.NotNull(sessions);
        Assert.IsType<List<Session>>(sessions);
        Assert.NotEmpty(sessions);
        Assert.All(sessions, s => Assert.False(string.IsNullOrWhiteSpace(s.Title)));
    }
} 