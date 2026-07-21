using Kodiak.PortalDFe.Core.DTOs.Requests;
using Kodiak.PortalDFe.Core.DTOs.Responses;
using Kodiak.PortalDFe.UseCases.DfeParceiro;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kodiak.PortalDFe.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DfeParceiroController : ControllerBase
{
    private readonly SendDfeXmlUseCase _sendXmlUseCase;
    private readonly GetDfeXmlUseCase _getXmlUseCase;

    public DfeParceiroController(
        SendDfeXmlUseCase sendXmlUseCase,
        GetDfeXmlUseCase getXmlUseCase)
    {
        _sendXmlUseCase = sendXmlUseCase;
        _getXmlUseCase = getXmlUseCase;
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<DfeParceiroResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> SendXml([FromBody] SendDfeXmlRequest request)
    {
        var result = await _sendXmlUseCase.ExecuteAsync(request);
        if (!result.Success)
        {
            return BadRequest(result);
        }
        return CreatedAtAction(nameof(GetXml), new { id = result.Data!.IdDfeParceiro }, result);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<DfeXmlResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetXml(Guid id)
    {
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
        var result = await _getXmlUseCase.ExecuteAsync(id, ip);
        if (!result.Success)
        {
            return NotFound(result);
        }
        return Ok(result);
    }
}
