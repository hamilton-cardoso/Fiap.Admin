using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Fiap.Admin.Application;
using Fiap.Admin.Application.Services;

namespace Fiap.Admin.Api.Controllers;

[ApiController]
[Route("api/v1/matriculas")]
[Authorize(Policy = "AdminOnly")]
public class MatriculasController : ControllerBase
{
    private readonly IMatriculaService _matriculaService;

    public MatriculasController(IMatriculaService matriculaService)
    {
        _matriculaService = matriculaService;
    }

    [HttpPost]
    public async Task<IActionResult> Create(MatriculaCreateDto dto)
    {
        await _matriculaService.CreateAsync(dto);
        return Ok();
    }

    [HttpDelete("{alunoId}/{turmaId}")]
    public async Task<IActionResult> Delete(Guid alunoId, Guid turmaId)
    {
        await _matriculaService.DeleteAsync(alunoId, turmaId);
        return NoContent();
    }

    [HttpGet("turma/{turmaId}/alunos")]
    public async Task<ActionResult<PagedResult<AlunoListItemDto>>> ListAlunosDaTurma(
        Guid turmaId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        var result = await _matriculaService.ListAlunosDaTurmaAsync(turmaId, page, pageSize);
        return Ok(result);
    }
}