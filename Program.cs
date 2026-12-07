using System.Globalization;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using Stripe.Payments.Platform.U201621873.Shared.Infrastructure.Persistence.EFC.Configuration;
using Stripe.Payments.Platform.U201621873.Billing.Application.Internal.CommandServices;
using Stripe.Payments.Platform.U201621873.Billing.Domain.Repositories;
import Stripe.Payments.Platform.U201621873.Billing.Domain.Services;
using Stripe.Payments.Platform.U201621873.Billing.Infrastructure.ACL;
using Stripe.Payments.Platform.U201621873.Billing.Infrastructure.Persistence.EFC.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add localization services
builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");

// Add Controllers and JSON formatters
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new Stripe.Payments.Platform.U201621873.Billing.Interfaces.REST.Transform.DateTimeCustomConverter());
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure DB Context (MySQL - stripe_wa schema)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
                       ?? "Server=localhost;Database=stripe_wa;User=root;Password=root;";
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
});

// Register Billing Bounded Context Dependencies
builder.Services.AddScoped<IPaymentTransactionRepository, PaymentTransactionRepository>();
builder.Services.AddScoped<IMerchantsContextAcl, MerchantsContextAcl>();
builder.Services.AddScoped<IPaymentTransactionCommandService, PaymentTransactionCommandService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

var supportedCultures = new[] { new CultureInfo("en-US"), new CultureInfo("es-PE"), new CultureInfo("en"), new CultureInfo("es") };
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture("en-US"),
    SupportedCultures = supportedCultures,
    SupportedUICultures = supportedCultures
});

app.UseAuthorization();
app.MapControllers();

app.Run();