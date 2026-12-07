using Stripe.Payments.Platform.U201621873.Billing.Domain.Model.Aggregates;
using Stripe.Payments.Platform.U201621873.Billing.Domain.Repositories;
using Stripe.Payments.Platform.U201621873.Shared.Infrastructure.Persistence.EFC.Configuration;
using Stripe.Payments.Platform.U201621873.Shared.Infrastructure.Persistence.EFC.Repositories;

namespace Stripe.Payments.Platform.U201621873.Billing.Infrastructure.Persistence.EFC.Repositories;

/// <summary>
/// EF Core implementation of <see cref="IPaymentTransactionRepository"/>.
/// </summary>
/// <remarks>Author: Student U201621873</remarks>
public class PaymentTransactionRepository : BaseRepository<PaymentTransaction>, IPaymentTransactionRepository
{
    public PaymentTransactionRepository(AppDbContext context) : base(context) { }
}