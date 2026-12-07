namespace Stripe.Payments.Platform.U201621873.Billing.Interfaces.REST.Resources;

/// <summary>
/// Response resource representing a registered payment transaction.
/// </summary>
/// <param name="Id">Generated transaction identifier.</param>
/// <param name="AccountId">Account identifier.</param>
/// <param name="Payment">Monetary payload object.</param>
/// <param name="RecordedAt">Timestamp string formatted as "yyyy-MM-dd HH:mm:ss".</param>
/// <remarks>Author: Student U201621873</remarks>
public record PaymentTransactionResource(
    long Id,
    long AccountId,
    PaymentResource Payment,
    string RecordedAt
);