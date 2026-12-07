namespace Stripe.Payments.Platform.U201621873.Billing.Domain.Model.Events;

/// <summary>
/// Domain Event published when a high value payment (Amount > 1000.0) is registered.
/// </summary>
/// <param name="PaymentId">Unique identifier of the high value payment.</param>
/// <param name="AccountId">Identifier of the merchant account.</param>
/// <param name="Amount">Amount processed.</param>
/// <param name="Currency">Currency code.</param>
/// <remarks>Author: Student U201621873</remarks>
public record HighValueAlertEvent(long PaymentId, long AccountId, decimal Amount, string Currency);