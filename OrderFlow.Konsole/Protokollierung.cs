using Serilog;
using Serilog.Core;
using Serilog.Events;

namespace OrderFlow.Konsole;

static class Protokollierung
{
    const string Zeilenformat =
        "{Timestamp:HH:mm:ss} [{Level:u3}] {Message:lj}{NewLine}" +
        "{Exception}";

    // Pro Tag eine Datei, zum Beispiel orderflow-20270115.log.
    public static Logger ErstelleDateiausgabe()
    {
        string pfad = Path.Combine(
            AppContext.BaseDirectory, "protokoll", "orderflow-.log");

        // Mit LogEventLevel.Information steht jedes SQL im Protokoll.
        return new LoggerConfiguration()
            .MinimumLevel.Override(
                "Microsoft.EntityFrameworkCore", LogEventLevel.Warning)
            .WriteTo.File(pfad,
                outputTemplate: Zeilenformat,
                rollingInterval: RollingInterval.Day)
            .CreateLogger();
    }
}
