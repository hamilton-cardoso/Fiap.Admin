using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Fiap.Admin.Application;
using Fiap.Admin.Application.Services;

namespace Fiap.Admin.Api.Controllers;

[ApiController]
[Route("api/v1/alunos")]
[Authorize(Policy = "AdminOnly")]
public class AlunosController : ControllerBase
{
    private readonly IAlunoService _alunoService;

    public AlunosController(IAlunoService alunoService)
    {
        _alunoService = alunoService;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<AlunoListItemDto>>> List(
        [FromQuery] string? q,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        var result = await _alunoService.ListAsync(q, page, pageSize);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<AlunoListItemDto>> Get(Guid id)
    {
        var aluno = await _alunoService.GetAsync(id);
        return Ok(aluno);
    }

    [HttpPost]
    public async Task<ActionResult<AlunoListItemDto>> Create(AlunoCreateDto dto)
    {
        var aluno = await _alunoService.CreateAsync(dto);
        return CreatedAtAction(nameof(Get), new { id = aluno.Id }, aluno);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<AlunoListItemDto>> Update(Guid id, AlunoUpdateDto dto)
    {
        var aluno = await _alunoService.UpdateAsync(id, dto);
        return Ok(aluno);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _alunoService.DeleteAsync(id);
        return NoContent();
    }
}