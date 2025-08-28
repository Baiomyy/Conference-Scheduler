using Xyris.Problem2.Domain.Entities;

namespace Xyris.Problem2.Application.Interfaces.RepositoriesInterfaces;

public interface ISessionRepository
{
    List<Session> GetSessions();
}
