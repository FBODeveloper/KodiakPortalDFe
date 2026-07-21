namespace Kodiak.PortalDFe.Core.DTOs.Responses;

public class EmpresaKodiakResponse
{
    public Guid IdEmpresaKodiak { get; set; }
    public string CnpjEmpresaKodiak { get; set; } = string.Empty;
    public string RazaoEmpresaKodiak { get; set; } = string.Empty;
    public DateTime DataCadastro { get; set; }
    public bool Ativa { get; set; }
}
