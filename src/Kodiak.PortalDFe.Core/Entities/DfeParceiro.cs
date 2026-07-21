namespace Kodiak.PortalDFe.Core.Entities;

public class DfeParceiro
{
    public Guid IdDfeParceiro { get; set; }
    public DateTime DataIdDfeParceiro { get; set; }
    public string CnpjEmpresaKodiak { get; set; } = string.Empty;
    public string CnpjParceiroCliente { get; set; } = string.Empty;
    public int Modelo { get; set; }
    public int Serie { get; set; }
    public int Numero { get; set; }
    public decimal ValorDocumento { get; set; }
    public DateTime DataEmissao { get; set; }
    public bool Cancelada { get; set; }
    public string ChaveDfe { get; set; } = string.Empty;
    public DateTime DataLog { get; set; }
    public DateTime? DataVisualizacao { get; set; }
    public string? IpVisualizacao { get; set; }
    public byte[] Hash { get; set; } = Array.Empty<byte>();
}
