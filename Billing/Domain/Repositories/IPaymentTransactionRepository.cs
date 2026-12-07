using Stripe.Payments.Platform.U201621873.Billing.Domain.Model.Aggregates;
using Stripe.Payments.Platform.U201621873.Shared.Domain.Repositories;

namespace Stripe.Payments.Platform.U201621873.Billing.Domain.Repositories;

/// <summary>
/// Repository interface for managing <see cref="PaymentTransaction"/> aggregates.
/// </summary>
/// <remarks>Author: Student U201621873</remarks>
public interface IPaymentTransactionRepository : IBaseRepository<PaymentTransaction>
{
}