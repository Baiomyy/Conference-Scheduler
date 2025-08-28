using Xyris.Problem2.Application.Interfaces.RepositoriesInterfaces;
using Xyris.Problem2.Application.Interfaces.ServicesInterfaces;
using Xyris.Problem2.Domain.Entities;

namespace Xyris.Problem2.Application.Services;

public class SchedulerService(ISessionRepository sessionRepository) : ISchedulerService
{
    private static readonly TimeSpan MorningStart = new TimeSpan(9, 0, 0);
    private static readonly TimeSpan MorningEnd = new TimeSpan(12, 0, 0);
    private static readonly TimeSpan LunchStart = new TimeSpan(12, 0, 0);
    private static readonly TimeSpan LunchEnd = new TimeSpan(1, 0, 0);
    private static readonly TimeSpan AfternoonStart = new TimeSpan(13, 0, 0);
    private static readonly TimeSpan SharingSessionEarliest = new(16, 0, 0);
    private static readonly TimeSpan SharingSessionLatest = new(17, 0, 0);
    private static readonly TimeSpan SharingSessionEnd = new(17, 30, 0);

    public Schedule GenerateSchedule()
    {
        var sessions = sessionRepository.GetSessions();
        var sortedSession = sessions.OrderByDescending(s => s.DurationInMinutes).ToList();
        var schedule = new Schedule();
        int trackNumber = 1;

        while (sortedSession.Any())
        {
            var track = new Track($"Track{trackNumber}");
            var remaining = new List<Session>(sortedSession);

            //Morning
            var morningSessions = FitSessions(remaining, MorningStart, MorningEnd);
            AddScheduledSessions(track, morningSessions, MorningStart);
            RemoveScheduled(sortedSession, morningSessions);

            //Lunch
            track.AddSession(new ScheduledSession(new Session("Lunch", 60), LunchStart));

            //Afternoon
            var afternoonSessions = FitSessions(sortedSession, AfternoonStart, SharingSessionLatest);
            AddScheduledSessions(track, afternoonSessions, AfternoonStart);
            RemoveScheduled(sortedSession, afternoonSessions);

            // Sharing session
            var lastSession = track.Sessions.LastOrDefault();
            var lastAfternoonEnd = lastSession?.StartTime.Add(TimeSpan.FromMinutes(lastSession?.Session.DurationInMinutes ?? 0)) ?? AfternoonStart;
            var sharingStart = lastAfternoonEnd < SharingSessionEarliest ? SharingSessionEarliest : lastAfternoonEnd;
            var duration = (int)(SharingSessionEnd - sharingStart).TotalMinutes;
            track.AddSession(new ScheduledSession(new Session("Sharing Session", duration), sharingStart));

            schedule.AddTrack(track);
            trackNumber++;
        }

        return schedule;
    }

    private List<Session> FitSessions(List<Session> sessions, TimeSpan start, TimeSpan end)
    {
        var result = new List<Session>();
        int total = 0;
        foreach (var session in sessions)
        {
            if (total + session.DurationInMinutes <= (end - start).TotalMinutes)
            {
                result.Add(session);
                total += session.DurationInMinutes;
            }
        }
        return result;
    }
    private void AddScheduledSessions(Track track, List<Session> sessions, TimeSpan start)
    {
        var current = start;
        foreach (var session in sessions)
        {
            track.AddSession(new ScheduledSession(session, current));
            current = current.Add(TimeSpan.FromMinutes(session.DurationInMinutes));
        }
    }

    private void RemoveScheduled(List<Session> all, List<Session> scheduled)
    {
        foreach (var session in scheduled)
        {
            all.Remove(session);
        }
    }


}
