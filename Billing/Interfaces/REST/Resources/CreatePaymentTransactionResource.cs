namespace Stripe.Payments.Platform.U201621873.Billing.Interfaces.REST.Resources;

/// <summary>
/// Request resource for creating a payment transaction.
/// </summary>
/// <param name="AccountId">Account identifier.</param>
/// <param name="Payment">Monetary amount and currency object.</param>
/// <param name="RecordedAt">Formatted string timestamp "yyyy-MM-dd HH:mm:ss".</param>
/// <remarks>Author: Student U201621873</remarks>
public record CreatePaymentTransactionResource(
    long AccountId,
    PaymentResource Payment,
    string RecordedAt
);

/// <summary>
/// Embedded payment resource.
/// </summary>
public record PaymentResource(decimal Amount, string Currency);