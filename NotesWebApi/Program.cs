using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using NotesPersistence;
using Serilog;
using Serilog.Events;

namespace NotesWebApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Override("Microsoft", LogEventLevel.Information)
                .WriteTo.File("NotesWebAppLog-.txt",rollingInterval: RollingInterval.Day).CreateLogger();
            var host = CreateHostBuilder(args).Build();
            using (var scope = host.Services.CreateScope())
            {
                var serviceProvider = scope.ServiceProvider;
                try
                    {
                    var context = serviceProvider.GetRequiredService<NotesDbContext>();
                    DbInitializer.Initialize(context);
                    }
                catch (Exception exeption) 
                    {
                    Log.Fatal(exeption, "Ann error occured whil app initialization");
                    }

            }

            host.Run();
        }
        
        public static IHostBuilder CreateHostBuilder(string[] args)=>Host.CreateDefaultBuilder(args).UseSerilog()
            .ConfigureWebHostDefaults(webBuilder => 
            { webBuilder.UseStartup<Startup>(); });

    }
}