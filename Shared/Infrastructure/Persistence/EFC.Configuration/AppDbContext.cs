using Microsoft.EntityFrameworkCore;
using Stripe.Payments.Platform.U201621873.Billing.Domain.Model.Aggregates;
using Stripe.Payments.Platform.U201621873.Shared.Infrastructure.Persistence.EFC.Configuration;

namespace Stripe.Payments.Platform.U201621873.Shared.Infrastructure.Persistence.EFC.Configuration;

/// <summary>
/// DbContext representing the database schema for the application.
/// </summary>
/// <remarks>Author: Student U201621873</remarks>
public class AppDbContext : DbContext
{
    public DbSet<PaymentTransaction> PaymentTransactions { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Billing Bounded Context - PaymentTransaction Configuration
        modelBuilder.Entity<PaymentTransaction>(builder =>
        {
            builder.ToTable("payment_transactions");
            builder.HasKey(pt => pt.Id);
            builder.Property(pt => pt.Id).ValueGeneratedOnAdd();
            builder.Property(pt => pt.AccountId).IsRequired();
            builder.Property(pt => pt.RecordedAt).IsRequired();

            builder.OwnsOne(pt => pt.Payment, money =>
            {
                money.Property(m => m.Amount).HasColumnName("amount").HasPrecision(18, 2).IsRequired();
                money.Property(m => m.Currency).HasColumnName("currency").HasMaxLength(10).IsRequired();
            });

            builder.Property(pt => pt.CreatedAt).IsRequired();
            builder.Property(pt => pt.UpdatedAt).IsRequired();
        });

        // Apply snake_case naming strategy across all tables and columns
        foreach (var entity in modelBuilder.Model.GetEntityTypes())
        {
            entity.SetTableName(entity.GetTableName()?.ToSnakeCase());
            foreach (var property in entity.GetProperties())
            {
                property.SetColumnName(property.GetColumnName().ToSnakeCase());
            }
        }
    }
}