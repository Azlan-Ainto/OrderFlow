using Serilog;
using Serilog.Core;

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

        return new LoggerConfiguration()
            .WriteTo.File(pfad,
                outputTemplate: Zeilenformat,
                rollingInterval: RollingInterval.Day)
            .CreateLogger();
    }
}
