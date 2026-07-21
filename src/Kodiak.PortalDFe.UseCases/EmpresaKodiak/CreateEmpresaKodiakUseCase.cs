using Kodiak.PortalDFe.Core.DTOs.Requests;
using Kodiak.PortalDFe.Core.DTOs.Responses;
using Kodiak.PortalDFe.Core.Entities;
using Kodiak.PortalDFe.Core.Interfaces;

namespace Kodiak.PortalDFe.UseCases.EmpresaKodiak;

public class CreateEmpresaKodiakUseCase
{
    private readonly IEmpresaKodiakRepository _repository;

    public CreateEmpresaKodiakUseCase(IEmpresaKodiakRepository repository)
    {
        _repository = repository;
    }

    public async Task<ApiResponse<EmpresaKodiakResponse>> ExecuteAsync(CreateEmpresaKodiakRequest request)
    {
        var existing = await _repository.GetByCnpjAsync(request.CnpjEmpresaKodiak);
        if (existing != null)
        {
            return ApiResponse<EmpresaKodiakResponse>.Fail("CNPJ já cadastrado");
        }

        var empresa = new Core.Entities.EmpresaKodiak
        {
            IdEmpresaKodiak = Guid.NewGuid(),
            CnpjEmpresaKodiak = request.CnpjEmpresaKodiak,
            RazaoEmpresaKodiak = request.RazaoEmpresaKodiak,
            DataCadastro = DateTime.UtcNow,
            ChaveAcesso = request.ChaveAcesso,
            Ativa = true
        };

        await _repository.CreateAsync(empresa);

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
