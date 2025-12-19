using System.ComponentModel.DataAnnotations;
using Payments.Idempotency.Api.Models;
using Payments.Idempotency.Api.Services;
using Payments.Idempotency.Api.Services.Idempotency;
using Payments.Idempotency.Api.Services.Infrastructure;
using Payments.Idempotency.Api.Services.Payments;
using Payments.Idempotency.Api.Services.Validation;

var builder = WebApplication.CreateBuilder(args);

// OpenAPI (ASP.NET Core .NET 9 minimal OpenAPI)
builder.Services.AddOpenApi();

// ===== DI registrations =====

// Cross-cutting services
builder.Services.AddSingleton<IClock, SystemClock>();
builder.Services.AddSingleton<ITransactionIdGenerator, GuidTransactionIdGenerator>();
builder.Services.AddSingleton<IPaymentRequestValidator, DataAnnotationsPaymentRequestValidator>();

// Idempotency store (in-memory for now)
var entryTimeToLive = TimeSpan.FromSeconds(5);  // in PROD code, I would make this configurable
builder.Services.AddSingleton<IIdempotencyStore>(sp =>
    new InMemoryIdempotencyStore(
        entryTimeToLive,
        sp.GetRequiredService<IClock>()));

// Orchestrator/service
builder.Services.AddScoped<IPaymentProcessor, PaymentProcessor>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Health check endpoint
app.MapGet("/health", () => Results.Ok(new { status = "Healthy" }))
   .WithName("Health");

// Payment endpoint (demo)
app.MapPost("/payments", (PaymentRequest request, IPaymentProcessor processor) =>
{
    try
    {
        var response = processor.ProcessPayment(request);
        return Results.Ok(response);
    }
    catch (ValidationException ex)
    {
        return Results.Problem(
            title: "Validation failed",
            detail: ex.Message,
            statusCode: StatusCodes.Status400BadRequest);
    }
})
.WithName("ProcessPayment")
   .WithOpenApi(op =>
   {
       op.Summary = "Processes a payment request with idempotency support";
       op.Description = "Repeated requests with the same idempotency key return the same result.";
       return op;
   });

app.Run();
