using Stripe.Payments.Platform.U201621873.Billing.Domain.Model.Aggregates;
using Stripe.Payments.Platform.U201621873.Billing.Domain.Model.Commands;

namespace Stripe.Payments.Platform.U201621873.Billing.Application.Internal.CommandServices;

/// <summary>
/// Application service interface for processing payment commands.
/// </summary>
/// <remarks>Author: Student U201621873</remarks>
public interface IPaymentTransactionCommandService
{
    /// <summary>
    /// Handles creation of a payment transaction with ACL verification and domain events.
    /// </summary>
    /// <param name="command">Command carrying payment creation payload.</param>
    /// <returns>Created payment transaction instance.</returns>
    Task<PaymentTransaction> HandleAsync(CreatePaymentTransactionCommand command);
}