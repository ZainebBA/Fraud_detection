namespace BuildingBlocks.Contracts;

// Événements échangés via RabbitMQ (MassTransit).
// Ils sont définis ICI, une seule fois, car MassTransit identifie un message par son nom ET son namespace.

/// <summary>Transaction -> Fraud : un virement vient d'être créé (statut EnAttente).</summary>
public record TransactionCreated(
    Guid TransactionId,
    Guid CompteSourceId,
    Guid CompteDestId,
    Guid ClientId,
    decimal Montant,
    DateTime Date);

/// <summary>Fraud -> Transaction, Account : le virement est accepté.</summary>
public record TransactionApproved(
    Guid TransactionId,
    Guid CompteSourceId,
    Guid CompteDestId,
    decimal Montant);

/// <summary>Fraud -> Transaction, Account : le virement est bloqué.</summary>
public record TransactionBlocked(
    Guid TransactionId,
    string Motif);

/// <summary>Fraud -> Notification : une alerte de fraude a été créée.</summary>
public record AlertRaised(
    Guid AlerteId,
    Guid TransactionId,
    Guid ClientId,
    string Message);
