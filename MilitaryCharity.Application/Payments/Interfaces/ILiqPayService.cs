using MilitaryCharity.Application.Payments.Models;

namespace MilitaryCharity.Application.Payments.Interfaces;

public interface ILiqPayService
{
    LiqPayForm CreatePaymentForm(LiqPayPaymentRequest request);
    bool ValidateSignature(string data, string signature);
    LiqPayCallbackPayload DecodePayload(string data);
    LiqPayMetadata? DecodeMetadata(string? info);
}

