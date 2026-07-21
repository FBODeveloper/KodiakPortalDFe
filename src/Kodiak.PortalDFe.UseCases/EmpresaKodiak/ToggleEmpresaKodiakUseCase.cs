using Kodiak.PortalDFe.Core.DTOs.Responses;
using Kodiak.PortalDFe.Core.Interfaces;

namespace Kodiak.PortalDFe.UseCases.EmpresaKodiak;

public class ToggleEmpresaKodiakUseCase
{
    private readonly IEmpresaKodiakRepository _repository;

    public ToggleEmpresaKodiakUseCase(IEmpresaKodiakRepository repository)
    {
        _repository = repository;
    }

    public async Task<ApiResponse> ExecuteAsync(Guid id)
    {
        var empresa = await _repository.GetByIdAsync(id);
        if (empresa == null)
        {
            return ApiResponse.Fail("Empresa não encontrada");
        }

        await _repository.ToggleAsync(id, !empresa.Ativa);

        return ApiResponse.Ok();
    }
}
