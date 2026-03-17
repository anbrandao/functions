using catalogo.Domain.Entities;
using catalogo.Infra.Ef;
using Contracts;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace Catalog.Functions.Functions
{

    public class AddGameToLibrary
    {
        private readonly ILogger<AddGameToLibrary> _logger;
        private readonly CatalogDbContext _db;

        public AddGameToLibrary(ILogger<AddGameToLibrary> logger, CatalogDbContext db)
        { _logger = logger; _db = db; }

        [Function(nameof(AddGameToLibrary))]
        public async Task Run(
            [RabbitMQTrigger("payments.payment-processed", ConnectionStringSetting = "RabbitMQ__Connection")]
        PaymentProcessedEvent evt)
        {
            if (evt.Status != PaymentStatus.Approved) return;

            var entity = new UserGame
            {
                Id = Guid.NewGuid(),
                UserId = evt.UserId,
                GameId = evt.GameId,
                AddedAtUtc = DateTime.UtcNow
            };

            _db.UserGames.Add(entity);
            await _db.SaveChangesAsync();

            _logger.LogInformation("Game {GameId} adicionado à biblioteca do User {UserId}", evt.GameId, evt.UserId);
        }
    }
}
