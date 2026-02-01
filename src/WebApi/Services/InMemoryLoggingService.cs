using System.Collections.Generic;

namespace WebApi.Services;

public class InMemoryLoggingService
{
    private readonly List<string> _logs = new List<string>();

    public void AddLog(string log)
    {
        _logs.Add(log);
    }

    public List<string> GetLogs()
    {
        return _logs;
    }
}
