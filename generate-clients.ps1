# Script para gerar clientes TypeScript e C# a partir do OpenAPI
# Uso: .\generate-clients.ps1 [url_da_api]

param(
    [string]$ApiUrl = "http://localhost:5019"
)

$swaggerUrl = "$ApiUrl/swagger/v1/swagger.json"
$outputTs = "src\Kodiak.PortalDFe.Client\TypeScript\KodiakPortalDFeClient.ts"
$outputCs = "src\Kodiak.PortalDFe.Client\CSharp\KodiakPortalDFeClient.cs"

# Desabilitar validação SSL para ambiente de desenvolvimento
add-type @"
using System.Net;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
public class TrustAllCertsPolicy : ICertificatePolicy {
    public bool CheckValidationResult(
        ServicePoint srvPoint, X509Certificate certificate,
        WebRequest request, int certificateProblem) {
        return true;
    }
}
"@
[System.Net.ServicePointManager]::CertificatePolicy = New-Object TrustAllCertsPolicy
[System.Net.ServicePointManager]::SecurityProtocol = [System.Net.SecurityProtocolType]::Tls12

Write-Host "Gerando clientes a partir de: $swaggerUrl" -ForegroundColor Cyan

# Gerar cliente TypeScript
Write-Host "Gerando TypeScript..." -ForegroundColor Yellow
nswag openapi2tsclient /input:$swaggerUrl /output:$outputTs /className:KodiakPortalDFeClient /template:Fetch /useAbortSignal:false /generateResponseClasses:true /generateClientInterfaces:true

$tsOk = $LASTEXITCODE -eq 0

# Gerar cliente C#
Write-Host "Gerando C#..." -ForegroundColor Yellow
nswag openapi2csclient /input:$swaggerUrl /output:$outputCs /namespace:Kodiak.PortalDFe.Client /useBaseUrl:true /generateClientInterfaces:true /generateExceptionClasses:true /exceptionClass:ApiException /generateResponseClasses:true

$csOk = $LASTEXITCODE -eq 0

if ($tsOk -and $csOk) {
    Write-Host "Clientes gerados com sucesso!" -ForegroundColor Green
    Write-Host "  TypeScript: $outputTs" -ForegroundColor Yellow
    Write-Host "  C#:         $outputCs" -ForegroundColor Yellow
} else {
    Write-Host "Erro ao gerar clientes." -ForegroundColor Red
    exit 1
}

