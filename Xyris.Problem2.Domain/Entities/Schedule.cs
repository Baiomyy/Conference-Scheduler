namespace Xyris.Problem2.Domain.Entities;

public class Schedule
{
    public List<Track> Tracks = new();

    public void AddTrack(Track track)
    {
        if (track == null)
            throw new ArgumentNullException(nameof(track));
        Tracks.Add(track);
    }
}
