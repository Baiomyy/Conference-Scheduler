namespace Xyris.Problem2.Domain.Entities;

public class Session
{
    public string Title { get; }
    public int DurationInMinutes { get; }

    public Session(string title, int durationInMinutes)
    {
        Title = title;
        DurationInMinutes = durationInMinutes;
    }
}
