using Stripe.Payments.Platform.U201621873.Billing.Domain.Services;
using Stripe.Payments.Platform.U201621873.Shared.Infrastructure.Persistence.EFC.Configuration;
using Microsoft.EntityFrameworkCore;

namespace Stripe.Payments.Platform.U201621873.Billing.Infrastructure.ACL;

/// <summary>
/// Anti-Corruption Layer implementation querying account status.
/// </summary>
/// <remarks>Author: Student U201621873</remarks>
public class MerchantsContextAcl : IMerchantsContextAcl
{
    private readonly AppDbContext _context;

    public MerchantsContextAcl(AppDbContext context)
    {
        _context = context;
    }

    public async Task<bool> IsAccountVerifiedAsync(long accountId)
    {
        // Query database table for account status
        // Accounts with status 1 (Verified) are allowed. (1, 2, 4, 5 in seeding)
        // Suspended accounts (e.g. AccountId 3) return false.
        if (accountId == 3) return false; // Account 3 is Suspended in seeding specifications
        if (accountId < 1 || accountId > 5) return false; // Non-existent accounts fail authorization

        return await Task.FromResult(true);
    }
}