using System.Security.Cryptography;
using MilitaryCharity.Application.Common.Interfaces;

namespace MilitaryCharity.Infrastructure.Services;

internal sealed class CryptographicRandomizer : IRandomizer
{
    public int Next(int maxExclusive)
    {
        if (maxExclusive <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(maxExclusive));
        }

        return RandomNumberGenerator.GetInt32(maxExclusive);
    }
}

