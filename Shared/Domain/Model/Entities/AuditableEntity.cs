namespace Stripe.Payments.Platform.U201621873.Shared.Domain.Model.Entities;

/// <summary>
/// Abstract base class for domain entities containing audit metadata.
/// </summary>
/// <remarks>Author: Student U201621873</remarks>
public abstract class AuditableEntity
{
    /// <summary>
    /// Gets or sets the entity creation date.
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Gets or sets the entity last update date.
    /// </summary>
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}