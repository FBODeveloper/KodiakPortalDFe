namespace Kodiak.PortalDFe.Core.Interfaces;

public interface IHashService
{
    byte[] ComputeSha256(byte[] data);
    bool Verify(byte[] data, byte[] expectedHash);
}
