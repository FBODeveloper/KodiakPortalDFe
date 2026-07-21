using Kodiak.PortalDFe.Core.DTOs.Responses;
using Kodiak.PortalDFe.Core.Interfaces;

namespace Kodiak.PortalDFe.UseCases.EmpresaKodiak;

public class GetByIdEmpresaKodiakUseCase
{
    private readonly IEmpresaKodiakRepository _repository;

    public GetByIdEmpresaKodiakUseCase(IEmpresaKodiakRepository repository)
    {
        _repository = repository;
    }

    public async Task<ApiResponse<EmpresaKodiakResponse>> ExecuteAsync(Guid id)
    {
        var empresa = await _repository.GetByIdAsync(id);
        if (empresa == null)
        {
            return ApiResponse<EmpresaKodiakResponse>.Fail("Empresa não encontrada");
        }

        return ApiResponse<EmpresaKodiakResponse>.Ok(MapToResponse(empresa));
    }

    private static EmpresaKodiakResponse MapToResponse(Core.Entities.EmpresaKodiak empresa)
    {
        return new EmpresaKodiakResponse
        {
            IdEmpresaKodiak = empresa.IdEmpresaKodiak,
            CnpjEmpresaKodiak = empresa.CnpjEmpresaKodiak,
            RazaoEmpresaKodiak = empresa.RazaoEmpresaKodiak,
            DataCadastro = empresa.DataCadastro,
            Ativa = empresa.Ativa
        };
    }
}
