using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace MediHub.Functions.Scheduling;

public class GetSchedule
{
    private readonly ILogger<GetSchedule> _logger;

    public GetSchedule(ILogger<GetSchedule> logger)
    {
        _logger = logger;
    }

    [Function("GetSchedule")]
    public IActionResult Run([HttpTrigger(AuthorizationLevel.Anonymous, "get", "post")] HttpRequest req)
    {
        _logger.LogInformation("C# HTTP trigger function processed a request.");
        return new OkObjectResult("Welcome to Azure Functions!");
    }
}