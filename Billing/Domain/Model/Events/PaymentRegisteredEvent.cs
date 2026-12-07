namespace Stripe.Payments.Platform.U201621873.Billing.Domain.Model.Events;

/// <summary>
/// Domain Event published when a payment transaction is successfully registered.
/// </summary>
/// <param name="PaymentId">Unique identifier of the registered payment.</param>
/// <param name="AccountId">Identifier of the merchant account.</param>
/// <param name="Amount">Amount processed.</param>
/// <param name="Currency">Currency code.</param>
/// <remarks>Author: Student U201621873</remarks>
public record PaymentRegisteredEvent(long PaymentId, long AccountId, decimal Amount, string Currency);