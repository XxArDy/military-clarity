using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using MilitaryCharity.Application.Payments.Interfaces;
using MilitaryCharity.Application.Payments.Models;
using MilitaryCharity.Infrastructure.Options;

namespace MilitaryCharity.Infrastructure.Payments;

internal sealed class LiqPayService : ILiqPayService
{
    private readonly LiqPayOptions _options;

    public LiqPayService(IOptions<LiqPayOptions> options)
    {
        _options = options.Value;
    }

    public LiqPayForm CreatePaymentForm(LiqPayPaymentRequest request)
    {
        var body = new Dictionary<string, object?>
        {
            ["public_key"] = _options.PublicKey,
            ["version"] = _options.Version,
            ["action"] = _options.Action,
            ["amount"] = request.Amount,
            ["currency"] = request.Currency,
            ["order_id"] = request.OrderId.ToString(),
            ["description"] = request.Description,
            ["server_url"] = _options.CallbackUrl,
            ["result_url"] = request.ResultUrl ?? _options.ResultUrl,
            ["sandbox"] = _options.Sandbox ? 1 : 0,
            ["info"] = request.Metadata
        };

        var json = JsonSerializer.Serialize(body);
        var data = Convert.ToBase64String(Encoding.UTF8.GetBytes(json));
        var signature = Sign(data);

        return new LiqPayForm(data, signature);
    }

    public bool ValidateSignature(string data, string signature)
    {
        var expected = Sign(data);
        return string.Equals(expected, signature, StringComparison.Ordinal);
    }

    public LiqPayCallbackPayload DecodePayload(string data)
    {
        var decoded = Encoding.UTF8.GetString(Convert.FromBase64String(data));
        var payload = JsonSerializer.Deserialize<LiqPayCallbackPayload>(decoded, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        if (payload is null)
        {
            throw new InvalidOperationException("Unable to decode LiqPay payload.");
        }

        return payload;
    }

    public LiqPayMetadata? DecodeMetadata(string? info)
    {
        if (string.IsNullOrWhiteSpace(info))
        {
            return null;
        }

        return JsonSerializer.Deserialize<LiqPayMetadata>(info, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });
    }

    private string Sign(string data)
    {
        var buffer = Encoding.UTF8.GetBytes(_options.PrivateKey + data + _options.PrivateKey);
        var hash = SHA1.HashData(buffer);
        return Convert.ToBase64String(hash);
    }
}
