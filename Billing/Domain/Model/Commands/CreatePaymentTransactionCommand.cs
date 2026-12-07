using Stripe.Payments.Platform.U201621873.Shared.Domain.Model.ValueObjects;

namespace Stripe.Payments.Platform.U201621873.Billing.Domain.Model.Commands;

/// <summary>
/// Command to create a new payment transaction.
/// </summary>
/// <param name="AccountId">Account ID associated with transaction.</param>
/// <param name="Payment">Monetary amount and currency value object.</param>
/// <param name="RecordedAt">Timestamp when transaction was recorded.</param>
/// <remarks>Author: Student U201621873</remarks>
public record CreatePaymentTransactionCommand(long AccountId, Money Payment, DateTime RecordedAt);