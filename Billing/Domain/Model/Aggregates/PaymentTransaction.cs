using Stripe.Payments.Platform.U201621873.Shared.Domain.Model.Entities;
using Stripe.Payments.Platform.U201621873.Shared.Domain.Model.ValueObjects;

namespace Stripe.Payments.Platform.U201621873.Billing.Domain.Model.Aggregates;

/// <summary>
/// PaymentTransaction Aggregate Root representing a payment processed in the Billing Context.
/// </summary>
/// <remarks>Author: Student U201621873</remarks>
public class PaymentTransaction : AuditableEntity
{
    /// <summary>
    /// Gets the unique identifier for the transaction.
    /// </summary>
    public long Id { get; private set; }

    /// <summary>
    /// Gets the account identifier associated with this transaction.
    /// </summary>
    public long AccountId { get; private set; }

    /// <summary>
    /// Gets the payment value object containing amount and currency.
    /// </summary>
    public Money Payment { get; private set; }

    /// <summary>
    /// Gets the timestamp when the transaction was recorded.
    /// </summary>
    public DateTime RecordedAt { get; private set; }

    protected PaymentTransaction() { }

    /// <summary>
    /// Initializes a new instance of <see cref="PaymentTransaction"/>.
    /// </summary>
    public PaymentTransaction(long accountId, Money payment, DateTime recordedAt)
    {
        if (recordedAt > DateTime.UtcNow.AddMinutes(1))
        {
            throw new ArgumentException("RecordedAt cannot be greater than DateTime.UtcNow.");
        }

        AccountId = accountId;
        Payment = payment ?? throw new ArgumentNullException(nameof(payment));
        RecordedAt = recordedAt;
    }

    /// <summary>
    /// Validates currency invariance rule. Currency must be USD.
    /// </summary>
    /// <returns>True if currency is USD, false otherwise.</returns>
    public bool ValidateCurrency()
    {
        return Payment != null && string.Equals(Payment.Currency, "USD", StringComparison.OrdinalIgnoreCase);
    }
}