using Microsoft.Extensions.Logging;
using Serilog;

namespace OrderFlow.Konsole;

static class Protokollierung
{
    const string Zeilenformat =
        "{Timestamp:HH:mm:ss} [{Level:u3}] {Message:lj}{NewLine}" +
        "{Exception}";

    // Pro Tag eine Datei, zum Beispiel orderflow-20270115.log.
    public static ILoggerFactory Erstelle()
    {
        string pfad = Path.Combine(
            AppContext.BaseDirectory, "protokoll", "orderflow-.log");

        Serilog.Core.Logger dateiausgabe = new LoggerConfiguration()
            .WriteTo.File(pfad,
                outputTemplate: Zeilenformat,
                rollingInterval: RollingInterval.Day)
            .CreateLogger();

        return LoggerFactory.Create(einstellungen =>
            einstellungen.AddSerilog(dateiausgabe, dispose: true));
    }
}
