namespace Kodiak.PortalDFe.Core.DTOs.Requests;

public class SendDfeXmlRequest
{
    public string CnpjEmpresaKodiak { get; set; } = string.Empty;
    public string CnpjParceiroCliente { get; set; } = string.Empty;
    public int Modelo { get; set; }
    public int Serie { get; set; }
    public int Numero { get; set; }
    public decimal ValorDocumento { get; set; }
    public DateTime DataEmissao { get; set; }
    public bool Cancelada { get; set; }
    public string ChaveDfe { get; set; } = string.Empty;
    public string XmlContent { get; set; } = string.Empty;
}
