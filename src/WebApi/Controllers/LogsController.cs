using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using WebApi.Services;

[ApiController]
[Route("[controller]")]
public class LogsController : ControllerBase
{
    private readonly InMemoryLoggingService _loggingService;

    public LogsController(InMemoryLoggingService loggingService)
    {
        _loggingService = loggingService;
    }

    [HttpGet]
    public List<string> Get()
    {
        return _loggingService.GetLogs();
    }
}
