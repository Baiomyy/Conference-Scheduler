using Microsoft.Extensions.DependencyInjection;
using Xyris.Problem2.Application.Interfaces.RepositoriesInterfaces;
using Xyris.Problem2.Application.Interfaces.ServicesInterfaces;
using Xyris.Problem2.Application.Services;
using Xyris.Problem2.Infrastructure.Repositories;

namespace Xyris.Problem2.ConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1. Setup DI
            var services = new ServiceCollection();

            // 2. Register dependencies
            services.AddScoped<ISessionRepository, SessionRepository>();
            services.AddScoped<ISchedulerService, SchedulerService>();

            // 3. Build service provider
            var provider = services.BuildServiceProvider();

            // 4. Resolve the top-level service (SchedulerService)
            var schedulerService = provider.GetRequiredService<ISchedulerService>();

            // 5. Use the service
            var schedule = schedulerService.GenerateSchedule();

            foreach (var track in schedule.Tracks)
            {
                Console.WriteLine($"{track.Name}");
                Console.WriteLine("Time | Session Name | Duration");
                Console.WriteLine("--------|---------------------------------------------|----------");
                foreach (var scheduled in track.Sessions)
                {
                    string time = DateTime.Today.Add(scheduled.StartTime).ToString("hh:mmtt");
                    string title = scheduled.Session.Title;
                    string duration = scheduled.Session.DurationInMinutes == 5 ? "lightning" : $"{scheduled.Session.DurationInMinutes}min";
                    Console.WriteLine($"{time} | {title} | {duration}");
                }
                Console.WriteLine();
            }
        }
    }
}
