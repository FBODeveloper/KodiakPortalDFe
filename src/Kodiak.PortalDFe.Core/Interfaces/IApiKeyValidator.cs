using Kodiak.PortalDFe.Core.Entities;

namespace Kodiak.PortalDFe.Core.Interfaces;

public interface IApiKeyValidator
{
    Task<EmpresaKodiak?> ValidateAsync(string apiKey);
}
