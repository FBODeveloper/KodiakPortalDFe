using Kodiak.PortalDFe.Core.DTOs.Responses;
using Kodiak.PortalDFe.Core.Interfaces;

namespace Kodiak.PortalDFe.UseCases.EmpresaKodiak;

public class GetAllEmpresaKodiakUseCase
{
    private readonly IEmpresaKodiakRepository _repository;

    public GetAllEmpresaKodiakUseCase(IEmpresaKodiakRepository repository)
    {
        _repository = repository;
    }

    public async Task<ApiResponse<List<EmpresaKodiakResponse>>> ExecuteAsync()
    {
        var empresas = await _repository.GetAllAsync();
        var response = empresas.Select(MapToResponse).ToList();
        return ApiResponse<List<EmpresaKodiakResponse>>.Ok(response);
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
