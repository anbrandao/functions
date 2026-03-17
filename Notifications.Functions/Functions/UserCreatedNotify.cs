using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using Contracts;

namespace Notifications.Functions;


public class UserCreatedNotify
{
    private readonly ILogger<UserCreatedNotify> _logger;
    public UserCreatedNotify(ILogger<UserCreatedNotify> logger) => _logger = logger;

    [Function(nameof(UserCreatedNotify))]
    public Task Run(
        [RabbitMQTrigger("users.user-created", ConnectionStringSetting = "RabbitMQ__Connection")]
        UserCreatedEvent evt)
    {
        _logger.LogInformation("[Notifications] Boas-vindas enviadas para {Email} (UserId {UserId})", evt.Email, evt.UserId);
        return Task.CompletedTask;
    }
}
