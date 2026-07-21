using Kodiak.PortalDFe.Core.DTOs.Requests;
using Kodiak.PortalDFe.Core.DTOs.Responses;
using Kodiak.PortalDFe.UseCases.EmpresaKodiak;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kodiak.PortalDFe.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[AllowAnonymous]
public class EmpresaKodiakController : ControllerBase
{
    private readonly CreateEmpresaKodiakUseCase _createUseCase;
    private readonly UpdateEmpresaKodiakUseCase _updateUseCase;
    private readonly ToggleEmpresaKodiakUseCase _toggleUseCase;
    private readonly GetAllEmpresaKodiakUseCase _getAllUseCase;
    private readonly GetByIdEmpresaKodiakUseCase _getByIdUseCase;

    public EmpresaKodiakController(
        CreateEmpresaKodiakUseCase createUseCase,
        UpdateEmpresaKodiakUseCase updateUseCase,
        ToggleEmpresaKodiakUseCase toggleUseCase,
        GetAllEmpresaKodiakUseCase getAllUseCase,
        GetByIdEmpresaKodiakUseCase getByIdUseCase)
    {
        _createUseCase = createUseCase;
        _updateUseCase = updateUseCase;
        _toggleUseCase = toggleUseCase;
        _getAllUseCase = getAllUseCase;
        _getByIdUseCase = getByIdUseCase;
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<EmpresaKodiakResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateEmpresaKodiakRequest request)
    {
        var result = await _createUseCase.ExecuteAsync(request);
        if (!result.Success)
        {
            return BadRequest(result);
        }
        return CreatedAtAction(nameof(GetById), new { id = result.Data!.IdEmpresaKodiak }, result);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<EmpresaKodiakResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _getByIdUseCase.ExecuteAsync(id);
        if (!result.Success)
        {
            return NotFound(result);
        }
        return Ok(result);
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<List<EmpresaKodiakResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        var result = await _getAllUseCase.ExecuteAsync();
        return Ok(result);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<EmpresaKodiakResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateEmpresaKodiakRequest request)
    {
        var result = await _updateUseCase.ExecuteAsync(id, request);
        if (!result.Success)
        {
            if (result.Errors.Any(e => e.Contains("não encontrada")))
            {
                return NotFound(result);
            }
            return BadRequest(result);
        }
        return Ok(result);
    }

    [HttpPatch("{id:guid}/toggle")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Toggle(Guid id)
    {
        var result = await _toggleUseCase.ExecuteAsync(id);
        if (!result.Success)
        {
            return NotFound(result);
        }
        return Ok(result);
    }
}
