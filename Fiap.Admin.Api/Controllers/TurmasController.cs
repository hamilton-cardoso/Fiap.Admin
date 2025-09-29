using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Fiap.Admin.Application;
using Fiap.Admin.Application.Services;

namespace Fiap.Admin.Api.Controllers;

[ApiController]
[Route("api/v1/turmas")]
[Authorize]
public class TurmasController : ControllerBase
{
    private readonly ITurmaService _turmaService;

    public TurmasController(ITurmaService turmaService)
    {
        _turmaService = turmaService;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<TurmaListItemDto>>> List(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        var result = await _turmaService.ListAsync(page, pageSize);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<TurmaListItemDto>> Get(Guid id)
    {
        var turma = await _turmaService.GetAsync(id);
        return Ok(turma);
    }

    [HttpPost]
    public async Task<ActionResult<TurmaListItemDto>> Create(TurmaCreateDto dto)
    {
        var turma = await _turmaService.CreateAsync(dto);
        return CreatedAtAction(nameof(Get), new { id = turma.Id }, turma);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<TurmaListItemDto>> Update(Guid id, TurmaUpdateDto dto)
    {
        var turma = await _turmaService.UpdateAsync(id, dto);
        return Ok(turma);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _turmaService.DeleteAsync(id);
        return NoContent();
    }
}