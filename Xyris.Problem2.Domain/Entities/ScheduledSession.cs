namespace Xyris.Problem2.Domain.Entities;

public class ScheduledSession
{
    public Session Session { get; }
    public TimeSpan StartTime { get; }

    public ScheduledSession(Session session, TimeSpan startTime)
    {
        Session = session;
        StartTime = startTime;
    }
}