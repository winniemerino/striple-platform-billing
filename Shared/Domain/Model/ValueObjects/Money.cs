namespace Stripe.Payments.Platform.U201621873.Shared.Domain.Model.ValueObjects;

/// <summary>
/// Value Object representing monetary values with amount and currency.
/// </summary>
/// <param name="Amount">Monetary amount.</param>
/// <param name="Currency">Monetary currency (e.g., USD).</param>
/// <remarks>Author: Student U201621873</remarks>
public record Money(decimal Amount, string Currency);