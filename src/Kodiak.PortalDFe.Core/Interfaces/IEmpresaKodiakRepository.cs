using Kodiak.PortalDFe.Core.Entities;

namespace Kodiak.PortalDFe.Core.Interfaces;

public interface IEmpresaKodiakRepository
{
    Task<EmpresaKodiak?> GetByIdAsync(Guid id);
    Task<IEnumerable<EmpresaKodiak>> GetAllAsync();
    Task<EmpresaKodiak?> GetByCnpjAsync(string cnpj);
    Task<Guid> CreateAsync(EmpresaKodiak empresa);
    Task UpdateAsync(EmpresaKodiak empresa);
    Task ToggleAsync(Guid id, bool ativa);
}
