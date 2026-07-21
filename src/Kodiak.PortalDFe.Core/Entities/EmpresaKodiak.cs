namespace Kodiak.PortalDFe.Core.Entities;

public class EmpresaKodiak
{
    public Guid IdEmpresaKodiak { get; set; }
    public string CnpjEmpresaKodiak { get; set; } = string.Empty;
    public string RazaoEmpresaKodiak { get; set; } = string.Empty;
    public DateTime DataCadastro { get; set; }
    public string? ChaveAcesso { get; set; }
    public bool Ativa { get; set; }
}
