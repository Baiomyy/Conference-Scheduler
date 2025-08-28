using Xyris.Problem2.Domain.Entities;

namespace Xyris.Problem2.Application.Interfaces.ServicesInterfaces;

public interface ISchedulerService
{
    Schedule GenerateSchedule();
}
