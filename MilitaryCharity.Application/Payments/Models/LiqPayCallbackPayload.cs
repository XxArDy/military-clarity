using System.Text.Json;
using System.Text.Json.Serialization;

namespace MilitaryCharity.Application.Payments.Models;

public sealed class LiqPayCallbackPayload
{
    [JsonPropertyName("status")]
    public string Status { get; init; } = string.Empty;

    [JsonPropertyName("order_id")]
    [JsonConverter(typeof(OrderIdConverter))]
    public string OrderId { get; init; } = string.Empty;

    [JsonPropertyName("amount")]
    public decimal Amount { get; init; }

    [JsonPropertyName("currency")]
    public string Currency { get; init; } = "UAH";

    [JsonPropertyName("payment_id")]
    [JsonConverter(typeof(PaymentIdConverter))]
    public string? PaymentId { get; init; }

    [JsonPropertyName("sender_phone")]
    public string? SenderPhone { get; init; }

    [JsonPropertyName("campaignId")]
    public Guid CampaignId { get; init; }

    [JsonPropertyName("userId")]
    public Guid? UserId { get; init; }

    [JsonPropertyName("isAnonymous")]
    public bool IsAnonymous { get; init; }

    [JsonPropertyName("info")]
    public string? Info { get; init; }
}

public sealed class PaymentIdConverter : JsonConverter<string?>
{
    public override string? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Null)
        {
            return null;
        }

        if (reader.TokenType == JsonTokenType.String)
        {
            return reader.GetString();
        }

        if (reader.TokenType == JsonTokenType.Number)
        {
            // Конвертуємо число в рядок
            if (reader.TryGetInt64(out var intValue))
            {
                return intValue.ToString();
            }
            
            if (reader.TryGetDouble(out var doubleValue))
            {
                return ((long)doubleValue).ToString();
            }
        }

        throw new JsonException($"Unexpected token type {reader.TokenType} for payment_id");
    }

    public override void Write(Utf8JsonWriter writer, string? value, JsonSerializerOptions options)
    {
        if (value is null)
        {
            writer.WriteNullValue();
        }
        else
        {
            writer.WriteStringValue(value);
        }
    }
}

public sealed class OrderIdConverter : JsonConverter<string>
{
    public override string Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.String)
        {
            return reader.GetString() ?? string.Empty;
        }

        if (reader.TokenType == JsonTokenType.Number)
        {
            // Конвертуємо число в рядок
            if (reader.TryGetInt64(out var intValue))
            {
                return intValue.ToString();
            }
            
            if (reader.TryGetDouble(out var doubleValue))
            {
                return ((long)doubleValue).ToString();
            }
        }

        throw new JsonException($"Unexpected token type {reader.TokenType} for order_id");
    }

    public override void Write(Utf8JsonWriter writer, string value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value);
    }
}
