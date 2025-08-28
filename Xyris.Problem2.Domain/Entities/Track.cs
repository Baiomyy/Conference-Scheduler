namespace Xyris.Problem2.Domain.Entities;

public class Track
{
    public List<ScheduledSession> Sessions { get; } = new();
    public string Name { get; }

    public Track(string name)
    {
        Name = name;
    }

    public void AddSession(ScheduledSession scheduledSession)
    {
        if (scheduledSession == null)
            throw new ArgumentNullException(nameof(scheduledSession));
        Sessions.Add(scheduledSession);
    }

}
