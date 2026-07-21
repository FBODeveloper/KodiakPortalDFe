using System.Text;
using Kodiak.PortalDFe.Core.DTOs.Requests;
using Kodiak.PortalDFe.Core.DTOs.Responses;
using Kodiak.PortalDFe.Core.Entities;
using Kodiak.PortalDFe.Core.Interfaces;

namespace Kodiak.PortalDFe.UseCases.DfeParceiro;

public class SendDfeXmlUseCase
{
    private readonly IDfeParceiroRepository _repository;
    private readonly IEmpresaKodiakRepository _empresaRepository;
    private readonly IFileStorageService _fileStorage;
    private readonly IHashService _hashService;

    public SendDfeXmlUseCase(
        IDfeParceiroRepository repository,
        IEmpresaKodiakRepository empresaRepository,
        IFileStorageService fileStorage,
        IHashService hashService)
    {
        _repository = repository;
        _empresaRepository = empresaRepository;
        _fileStorage = fileStorage;
        _hashService = hashService;
    }

    public async Task<ApiResponse<DfeParceiroResponse>> ExecuteAsync(SendDfeXmlRequest request)
    {
        var empresa = await _empresaRepository.GetByCnpjAsync(request.CnpjEmpresaKodiak);
        if (empresa == null)
        {
            return ApiResponse<DfeParceiroResponse>.Fail("Empresa Kodiak não encontrada");
        }

        if (!empresa.Ativa)
        {
            return ApiResponse<DfeParceiroResponse>.Fail("Empresa Kodiak está inativa");
        }

        var xmlBytes = Encoding.UTF8.GetBytes(request.XmlContent);
        var hash = _hashService.ComputeSha256(xmlBytes);

        var dfe = new Core.Entities.DfeParceiro
        {
            IdDfeParceiro = Guid.NewGuid(),
            DataIdDfeParceiro = DateTime.UtcNow,
            CnpjEmpresaKodiak = request.CnpjEmpresaKodiak,
            CnpjParceiroCliente = request.CnpjParceiroCliente,
            Modelo = request.Modelo,
            Serie = request.Serie,
            Numero = request.Numero,
            ValorDocumento = request.ValorDocumento,
            DataEmissao = request.DataEmissao,
            Cancelada = request.Cancelada,
            ChaveDfe = request.ChaveDfe,
            DataLog = DateTime.UtcNow,
            Hash = hash
        };

        await _repository.CreateAsync(dfe);
        await _fileStorage.SaveAsync(request.CnpjEmpresaKodiak, request.ChaveDfe, xmlBytes);

        return ApiResponse<DfeParceiroResponse>.Ok(MapToResponse(dfe));
    }

    private static DfeParceiroResponse MapToResponse(Core.Entities.DfeParceiro dfe)
    {
        return new DfeParceiroResponse
        {
            IdDfeParceiro = dfe.IdDfeParceiro,
            CnpjEmpresaKodiak = dfe.CnpjEmpresaKodiak,
            CnpjParceiroCliente = dfe.CnpjParceiroCliente,
            Modelo = dfe.Modelo,
            Serie = dfe.Serie,
            Numero = dfe.Numero,
            ValorDocumento = dfe.ValorDocumento,
            DataEmissao = dfe.DataEmissao,
            Cancelada = dfe.Cancelada,
            ChaveDfe = dfe.ChaveDfe,
            DataLog = dfe.DataLog
        };
    }
}
