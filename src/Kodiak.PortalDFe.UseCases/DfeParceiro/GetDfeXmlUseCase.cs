using System.Text;
using Kodiak.PortalDFe.Core.DTOs.Responses;
using Kodiak.PortalDFe.Core.Interfaces;

namespace Kodiak.PortalDFe.UseCases.DfeParceiro;

public class GetDfeXmlUseCase
{
    private readonly IDfeParceiroRepository _repository;
    private readonly IFileStorageService _fileStorage;

    public GetDfeXmlUseCase(
        IDfeParceiroRepository repository,
        IFileStorageService fileStorage)
    {
        _repository = repository;
        _fileStorage = fileStorage;
    }

    public async Task<ApiResponse<DfeXmlResponse>> ExecuteAsync(Guid id, string? ipVisualizacao = null)
    {
        var dfe = await _repository.GetByIdAsync(id);
        if (dfe == null)
        {
            return ApiResponse<DfeXmlResponse>.Fail("DFe não encontrado");
        }

        var xmlBytes = await _fileStorage.GetAsync(dfe.CnpjEmpresaKodiak, dfe.ChaveDfe);
        var xmlContent = Encoding.UTF8.GetString(xmlBytes);

        dfe.DataVisualizacao = DateTime.UtcNow;
        dfe.IpVisualizacao = ipVisualizacao;
        await _repository.UpdateAsync(dfe);

        return ApiResponse<DfeXmlResponse>.Ok(new DfeXmlResponse
        {
            IdDfeParceiro = dfe.IdDfeParceiro,
            ChaveDfe = dfe.ChaveDfe,
            XmlContent = xmlContent,
            DataVisualizacao = dfe.DataVisualizacao
        });
    }
}

public class DfeXmlResponse
{
    public Guid IdDfeParceiro { get; set; }
    public string ChaveDfe { get; set; } = string.Empty;
    public string XmlContent { get; set; } = string.Empty;
    public DateTime? DataVisualizacao { get; set; }
}
