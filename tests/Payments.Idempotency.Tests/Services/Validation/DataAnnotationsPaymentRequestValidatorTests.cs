using System;
using System.ComponentModel.DataAnnotations;
using Payments.Idempotency.Api.Models;
using Payments.Idempotency.Api.Services.Validation;
using Xunit;

namespace Payments.Idempotency.Tests.Services.Validation;

public sealed class DataAnnotationsPaymentRequestValidatorTests
{
    private readonly DataAnnotationsPaymentRequestValidator _validator = new();

    [Fact]
    public void ValidateAndThrow_WhenRequestIsNull_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => _validator.ValidateAndThrow(null!));
    }

    [Fact]
    public void ValidateAndThrow_WhenIdempotencyKeyIsInvalid_ThrowsValidationException()
    {
        var request = CreateValidRequest();
        request.IdempotencyKey = "bad key with spaces!"; // violates regex

        Assert.Throws<ValidationException>(() => _validator.ValidateAndThrow(request));
    }

    [Fact]
    public void ValidateAndThrow_WhenAccountIdIsInvalid_ThrowsValidationException()
    {
        var request = CreateValidRequest();
        request.AccountId = "acct-123"; // violates regex (only alphanumeric)

        Assert.Throws<ValidationException>(() => _validator.ValidateAndThrow(request));
    }

    [Fact]
    public void ValidateAndThrow_WhenAmountIsZero_ThrowsValidationException()
    {
        var request = CreateValidRequest();
        request.Amount = 0m; // violates [Range(0.01, ...)]

        Assert.Throws<ValidationException>(() => _validator.ValidateAndThrow(request));
    }

    [Fact]
    public void ValidateAndThrow_WhenAmountIsNegative_ThrowsValidationException()
    {
        var request = CreateValidRequest();
        request.Amount = -5m;

        Assert.Throws<ValidationException>(() => _validator.ValidateAndThrow(request));
    }

    [Fact]
    public void ValidateAndThrow_WhenPaymentMethodIsInvalid_ThrowsValidationException()
    {
        var request = CreateValidRequest();
        request.PaymentMethod = "Cash"; // violates regex: CreditCard|BankTransfer

        Assert.Throws<ValidationException>(() => _validator.ValidateAndThrow(request));
    }

    [Fact]
    public void ValidateAndThrow_WhenRequestIsValid_DoesNotThrow()
    {
        var request = CreateValidRequest();

        var ex = Record.Exception(() => _validator.ValidateAndThrow(request));

        Assert.Null(ex);
    }

    private static PaymentRequest CreateValidRequest() =>
        new()
        {
            IdempotencyKey = "abc-123",
            AccountId = "ACCT123",
            Amount = 12.34m,
            PaymentMethod = "CreditCard"
        };
}
