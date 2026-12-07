using System.Globalization;
using Stripe.Payments.Platform.U201621873.Billing.Domain.Model.Aggregates;
using Stripe.Payments.Platform.U201621873.Billing.Domain.Model.Commands;
using Stripe.Payments.Platform.U201621873.Billing.Interfaces.REST.Resources;
using Stripe.Payments.Platform.U201621873.Shared.Domain.Model.ValueObjects;

namespace Stripe.Payments.Platform.U201621873.Billing.Interfaces.REST.Transform;

/// <summary>
/// Assembler for mapping between payment transaction resources, commands, and aggregates.
/// </summary>
/// <remarks>Author: Student U201621873</remarks>
public static class PaymentTransactionAssembler
{
    private const string DateTimeFormat = "yyyy-MM-dd HH:mm:ss";

    public static CreatePaymentTransactionCommand ToCommandFromResource(CreatePaymentTransactionResource resource)
    {
        if (!DateTime.TryParseExact(resource.RecordedAt, DateTimeFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedDate))
        {
            throw new ArgumentException($"Invalid RecordedAt format. Required format: {DateTimeFormat}");
        }

        var money = new Money(resource.Payment.Amount, resource.Payment.Currency);
        return new CreatePaymentTransactionCommand(resource.AccountId, money, parsedDate);
    }

    public static PaymentTransactionResource ToResourceFromEntity(PaymentTransaction entity)
    {
        var paymentResource = new PaymentResource(entity.Payment.Amount, entity.Payment.Currency);
        var formattedDate = entity.RecordedAt.ToString(DateTimeFormat, CultureInfo.InvariantCulture);

        return new PaymentTransactionResource(entity.Id, entity.AccountId, paymentResource, formattedDate);
    }
}