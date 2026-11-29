namespace UniversityEventsConsole;

public class EventLogger
{
    private readonly string _logFilePath;

    public EventLogger(string logFilePath = "events-log.txt")
    {
        _logFilePath = logFilePath;
    }

    public void Log(string operation, string status, string? errorMessage = null)
    {
        string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
        string line = string.IsNullOrWhiteSpace(errorMessage)
            ? $"{timestamp} | {operation} | {status}"
            : $"{timestamp} | {operation} | {status}: {errorMessage}";

        File.AppendAllText(_logFilePath, line + Environment.NewLine);
    }
}