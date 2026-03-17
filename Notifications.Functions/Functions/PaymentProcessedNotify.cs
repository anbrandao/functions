using Contracts;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace Notifications.Functions.Functions;


public class PaymentProcessedNotify
{
    private readonly ILogger<PaymentProcessedNotify> _logger;
    public PaymentProcessedNotify(ILogger<PaymentProcessedNotify> logger) => _logger = logger;

    [Function(nameof(PaymentProcessedNotify))]
    public Task Run(
        [RabbitMQTrigger("payments.payment-processed", ConnectionStringSetting = "RabbitMQ__Connection")]
        PaymentProcessedEvent evt)
    {
        if (evt.Status == PaymentStatus.Approved)
            _logger.LogInformation("[Notifications] E-mail de confirmação enviado para User {UserId}", evt.UserId);
        else
            _logger.LogInformation("[Notifications] Pagamento REJEITADO para Order {OrderId}", evt.OrderId);

        return Task.CompletedTask;
    }
}

