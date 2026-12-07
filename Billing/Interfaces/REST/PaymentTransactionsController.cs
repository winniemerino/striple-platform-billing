using System.Net.Mime;
using Microsoft.AspNetCore.Mvc;
using Stripe.Payments.Platform.U201621873.Billing.Application.Internal.CommandServices;
using Stripe.Payments.Platform.U201621873.Billing.Interfaces.REST.Resources;
using Stripe.Payments.Platform.U201621873.Billing.Interfaces.REST.Transform;

namespace Stripe.Payments.Platform.U201621873.Billing.Interfaces.REST;

/// <summary>
/// Controller for managing Payment Transactions endpoint.
/// </summary>
/// <remarks>Author: Student U201621873</remarks>
[ApiController]
[Route("api/v1/payment-transactions")]
[Produces(MediaTypeNames.Application.Json)]
public class PaymentTransactionsController : ControllerBase
{
    private readonly IPaymentTransactionCommandService _paymentTransactionCommandService;

    public PaymentTransactionsController(IPaymentTransactionCommandService paymentTransactionCommandService)
    {
        _paymentTransactionCommandService = paymentTransactionCommandService;
    }

    /// <summary>
    /// Processes and registers a new payment transaction.
    /// </summary>
    /// <param name="resource">Transaction payload.</param>
    /// <returns>The newly created transaction without internal audit attributes.</returns>
    /// <response code="201">Returns the created transaction resource.</response>
    /// <response code="403">Account authorization or currency mismatch failed.</response>
    /// <response code="400">Invalid payload or date format.</response>
    [HttpPost]
    [ProducesResponseType(typeof(PaymentTransactionResource), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreatePaymentTransaction([FromBody] CreatePaymentTransactionResource resource)
    {
        try
        {
            var command = PaymentTransactionAssembler.ToCommandFromResource(resource);
            var result = await _paymentTransactionCommandService.HandleAsync(command);
            var responseResource = PaymentTransactionAssembler.ToResourceFromEntity(result);

            return StatusCode(StatusCodes.Status201Created, responseResource);
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("Account authorization or currency mismatch failed"))
        {
            return StatusCode(StatusCodes.Status403Forbidden, new { message = "Account authorization or currency mismatch failed" });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}