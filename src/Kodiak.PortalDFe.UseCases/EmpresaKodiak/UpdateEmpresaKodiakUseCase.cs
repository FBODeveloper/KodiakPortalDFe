using Kodiak.PortalDFe.Core.DTOs.Requests;
using Kodiak.PortalDFe.Core.DTOs.Responses;
using Kodiak.PortalDFe.Core.Entities;
using Kodiak.PortalDFe.Core.Interfaces;

namespace Kodiak.PortalDFe.UseCases.EmpresaKodiak;

public class UpdateEmpresaKodiakUseCase
{
    private readonly IEmpresaKodiakRepository _repository;

    public UpdateEmpresaKodiakUseCase(IEmpresaKodiakRepository repository)
    {
        _repository = repository;
    }

    public async Task<ApiResponse<EmpresaKodiakResponse>> ExecuteAsync(Guid id, UpdateEmpresaKodiakRequest request)
    {
        var empresa = await _repository.GetByIdAsync(id);
        if (empresa == null)
        {
            return ApiResponse<EmpresaKodiakResponse>.Fail("Empresa não encontrada");
        }

        var existingByCnpj = await _repository.GetByCnpjAsync(request.CnpjEmpresaKodiak);
        if (existingByCnpj != null && existingByCnpj.IdEmpresaKodiak != id)
        {
            return ApiResponse<EmpresaKodiakResponse>.Fail("CNPJ já cadastrado para outra empresa");
        }

        empresa.CnpjEmpresaKodiak = request.CnpjEmpresaKodiak;
        empresa.RazaoEmpresaKodiak = request.RazaoEmpresaKodiak;
        empresa.ChaveAcesso = request.ChaveAcesso;

        await _repository.UpdateAsync(empresa);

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
