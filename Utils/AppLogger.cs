using Serilog;
using Serilog.Core;

namespace GTWorldAPI.Utils; 

public static class AppLogger {
    private static readonly Logger log = new LoggerConfiguration()
        .WriteTo.File("C:\\Logs\\GTWorldAPI.log", rollingInterval: RollingInterval.Day)
        .CreateLogger();

    public static void Log(string message, string level, Exception? ex) {
        switch (level) {
            case "info":
                if (ex != null) {
                    log.Information("{@message}" +
                                    "{@exception}", message, ex.StackTrace);
                } else {
                    log.Information("{@message}", message);
                }
                break;
            case "error":
                if (ex != null) {
                    log.Error("{@message}" +
                                    "{@exception}", message, ex.StackTrace);
                } else {
                    log.Error("{@message}", message);
                }
                break;
            case "debug":
                if (ex != null) {
                    log.Debug("{@message}" +
                                    "{@exception}", message, ex.StackTrace);
                } else {
                    log.Debug("{@message}", message);
                }
                break;
            case "warning":
                if (ex != null) {
                    log.Warning("{@message}" +
                                    "{@exception}", message, ex.StackTrace);
                } else {
                    log.Warning("{@message}", message);
                }
                break;
            default:
                if (ex != null) {
                    log.Information("{@message}" +
                                    "{@exception}", message, ex.StackTrace);
                } else {
                    log.Information("{@message}", message);
                }
                break;
        }
    }
}