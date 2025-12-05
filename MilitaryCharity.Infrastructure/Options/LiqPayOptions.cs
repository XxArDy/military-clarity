namespace MilitaryCharity.Infrastructure.Options;

public sealed class LiqPayOptions
{
    public const string SectionName = "LiqPay";

    public string PublicKey { get; init; } = string.Empty;
    public string PrivateKey { get; init; } = string.Empty;
    public string CallbackUrl { get; init; } = string.Empty;
    public string ResultUrl { get; init; } = string.Empty;
    public string Action { get; init; } = "paydonate";
    public int Version { get; init; } = 3;
    public bool Sandbox { get; init; } = true;
}

