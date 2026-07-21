using Kodiak.PortalDFe.Core.Entities;

namespace Kodiak.PortalDFe.Core.Interfaces;

public interface IDfeParceiroRepository
{
    Task<DfeParceiro?> GetByIdAsync(Guid id);
    Task<IEnumerable<DfeParceiro>> GetByCnpjEmpresaAsync(string cnpjEmpresa);
    Task<Guid> CreateAsync(DfeParceiro dfe);
    Task UpdateAsync(DfeParceiro dfe);
}
