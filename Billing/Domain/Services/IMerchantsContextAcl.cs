namespace Stripe.Payments.Platform.U201621873.Billing.Domain.Services;

/// <summary>
/// Anti-Corruption Layer (ACL) interface to communicate with Merchants Bounded Context.
/// </summary>
/// <remarks>Author: Student U201621873</remarks>
public interface IMerchantsContextAcl
{
    /// <summary>
    /// Checks whether the specified account exists and is in Verified status.
    /// </summary>
    /// <param name="accountId">Account ID to check.</param>
    /// <returns>True if account exists and status is Verified; otherwise, false.</returns>
    Task<bool> IsAccountVerifiedAsync(long accountId);
}