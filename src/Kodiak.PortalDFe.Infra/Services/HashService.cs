using System.Security.Cryptography;
using Kodiak.PortalDFe.Core.Interfaces;

namespace Kodiak.PortalDFe.Infra.Services;

public class HashService : IHashService
{
    public byte[] ComputeSha256(byte[] data)
    {
        return SHA256.HashData(data);
    }

    public bool Verify(byte[] data, byte[] expectedHash)
    {
        var computedHash = ComputeSha256(data);
        return computedHash.SequenceEqual(expectedHash);
    }
}
