namespace Kodiak.PortalDFe.Core.DTOs.Requests;

public class UpdateEmpresaKodiakRequest
{
    public string CnpjEmpresaKodiak { get; set; } = string.Empty;
    public string RazaoEmpresaKodiak { get; set; } = string.Empty;
    public string? ChaveAcesso { get; set; }
}
