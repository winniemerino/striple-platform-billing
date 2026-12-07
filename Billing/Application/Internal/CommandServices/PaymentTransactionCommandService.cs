using Stripe.Payments.Platform.U201621873.Billing.Domain.Model.Aggregates;
using Stripe.Payments.Platform.U201621873.Billing.Domain.Model.Commands;
using Stripe.Payments.Platform.U201621873.Billing.Domain.Model.Events;
using Stripe.Payments.Platform.U201621873.Billing.Domain.Repositories;
using Stripe.Payments.Platform.U201621873.Billing.Domain.Services;
using Stripe.Payments.Platform.U201621873.Shared.Infrastructure.Persistence.EFC.Configuration;

namespace Stripe.Payments.Platform.U201621873.Billing.Application.Internal.CommandServices;

/// <summary>
/// Application service implementing <see cref="IPaymentTransactionCommandService"/>.
/// </summary>
/// <remarks>Author: Student U201621873</remarks>
public class PaymentTransactionCommandService : IPaymentTransactionCommandService
{
    private readonly IPaymentTransactionRepository _paymentTransactionRepository;
    private readonly IMerchantsContextAcl _merchantsContextAcl;
    private readonly AppDbContext _context;

    public PaymentTransactionCommandService(
        IPaymentTransactionRepository paymentTransactionRepository,
        IMerchantsContextAcl merchantsContextAcl,
        AppDbContext context)
    {
        _paymentTransactionRepository = paymentTransactionRepository;
        _merchantsContextAcl = merchantsContextAcl;
        _context = context;
    }

    public async Task<PaymentTransaction> HandleAsync(CreatePaymentTransactionCommand command)
    {
        // 1. ACL Validation: Check if Account is Verified
        var isVerified = await _merchantsContextAcl.IsAccountVerifiedAsync(command.AccountId);
        if (!isVerified)
        {
            throw new InvalidOperationException("Account authorization or currency mismatch failed");
        }

        // 2. Instantiate Aggregate
        var transaction = new PaymentTransaction(command.AccountId, command.Payment, command.RecordedAt);

        // 3. Domain Business Rule: Currency Invariance Check
        if (!transaction.ValidateCurrency())
        {
            throw new InvalidOperationException("Account authorization or currency mismatch failed");
        }

        // 4. Persist Aggregate
        await _paymentTransactionRepository.AddAsync(transaction);
        await _context.SaveChangesAsync();

        // 5. Emit Integration Events (Simulated/Cortex Mediator)
        var paymentRegisteredEvent = new PaymentRegisteredEvent(
            transaction.Id, transaction.AccountId, transaction.Payment.Amount, transaction.Payment.Currency);
        
        // Console output simulation for handler integration
        Console.WriteLine($"[Event Published] PaymentRegisteredEvent: PaymentId={transaction.Id}, AccountId={transaction.AccountId}");

        if (transaction.Payment.Amount > 1000.0m)
        {
            var highValueEvent = new HighValueAlertEvent(
                transaction.Id, transaction.AccountId, transaction.Payment.Amount, transaction.Payment.Currency);
            Console.WriteLine($"Alert: Account {transaction.AccountId} processed a high value payment of {transaction.Payment.Amount} {transaction.Payment.Currency}");
        }

        return transaction;
    }
}