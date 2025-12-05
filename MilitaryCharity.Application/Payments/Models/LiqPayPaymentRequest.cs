namespace MilitaryCharity.Application.Payments.Models;

public sealed record LiqPayPaymentRequest(
    Guid OrderId,
    decimal Amount,
    string Currency,
    string Description,
    string Metadata,
    string? ResultUrl = null);

