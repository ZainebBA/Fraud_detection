using BuildingBlocks.Contracts;
using MassTransit;

namespace Account.Consumers
{
    public class TransactionBlockedConsumer : IConsumer<TransactionBlocked>
    {
        private readonly ILogger<TransactionBlockedConsumer> _log;
        public TransactionBlockedConsumer(ILogger<TransactionBlockedConsumer> log) => _log = log;

        public Task Consume(ConsumeContext<TransactionBlocked> context)
        {
            // Aucun solde n'a été touché avant l'approbation : rien à compenser.
            _log.LogInformation("Transaction {Id} bloquée ({Motif}) : soldes inchangés",
                context.Message.TransactionId, context.Message.Motif);
            return Task.CompletedTask;
        }
    }
}
