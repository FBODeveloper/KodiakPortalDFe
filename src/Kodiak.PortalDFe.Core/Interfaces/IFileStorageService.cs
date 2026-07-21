namespace Kodiak.PortalDFe.Core.Interfaces;

public interface IFileStorageService
{
    Task SaveAsync(string cnpjEmpresa, string chaveDfe, byte[] content);
    Task<byte[]> GetAsync(string cnpjEmpresa, string chaveDfe);
    Task<bool> ExistsAsync(string cnpjEmpresa, string chaveDfe);
}
