using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Contracts;

namespace Payments.Functions;


public class ProcessPaymentFunction
{
    private readonly ILogger<ProcessPaymentFunction> _logger;

    public ProcessPaymentFunction(ILogger<ProcessPaymentFunction> logger) => _logger = logger;

    // Ouve mensagens da fila "orders.order-placed"
    [Function(nameof(ProcessPaymentFunction))]
    [RabbitMQOutput(QueueName = "payments.payment-processed", ConnectionStringSetting = "RabbitMQ__Connection")]
    public async Task<PaymentProcessedEvent> Run(
        [RabbitMQTrigger("orders.order-placed", ConnectionStringSetting = "RabbitMQ__Connection")]
        OrderPlacedEvent message,
        FunctionContext context)
    {
        // Gateway fake: aprova até 100.00 (igual ao seu serviço atual)
        bool approved = message.Price <= 100m;

        var evt = new PaymentProcessedEvent(
            message.OrderId, message.UserId, message.GameId, message.Price,
            approved ? PaymentStatus.Approved : PaymentStatus.Rejected,
            approved ? null : "Saldo insuficiente",
            DateTime.UtcNow);

        _logger.LogInformation("Pagamento {status} para Order {orderId}", evt.Status, evt.OrderId);

        // Retornando objeto publica na fila via RabbitMQOutput
        return await Task.FromResult(evt);
    }
}

