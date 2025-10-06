using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Projeto.Data;
using Projeto.Models;

[ApiController]
[Route("api/[controller]")]
public class HabilidadeController : ControllerBase
{
    private readonly AppDbContext _context;

    public HabilidadeController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<ActionResult<Habilidade>> AddHabilidade(Habilidade habilidade)
    {
        _context.Habilidades.Add(habilidade);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetHabilidadeById), new { id = habilidade.Id }, habilidade);
    }

    [HttpPost("multiple")]
    public async Task<ActionResult<IEnumerable<Habilidade>>> AddHabilidades(List<Habilidade> habilidades)
    {
        _context.Habilidades.AddRange(habilidades);
        await _context.SaveChangesAsync();
        return Ok(habilidades);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Habilidade>>> GetHabilidades()
    {
        return Ok(await _context.Habilidades.ToListAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetHabilidadeById(int id)
    {
        var habilidade = await _context.Habilidades.FindAsync(id);
        if (habilidade == null) return NotFound("Habilidade não encontrada");
        return Ok(habilidade);
    }

    [HttpGet("ultimo")]
    public async Task<IActionResult> GetUltimaHabilidade()
    {
        var ultimo = await _context.Habilidades
            .OrderByDescending(h => h.Id)
            .FirstOrDefaultAsync();

        if (ultimo == null) return NotFound("Nenhuma habilidade encontrada");
        return Ok(ultimo);
    }

    [HttpGet("personagem/{personagemId}")]
    public async Task<IActionResult> GetHabilidadesByPersonagemId(int personagemId)
    {
        var habilidades = await _context.Habilidades
            .Where(h => h.PersonagemId == personagemId)
            .ToListAsync();

        if (habilidades.Count == 0) return NotFound("Nenhuma habilidade encontrada para o personagem");
        return Ok(habilidades);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateHabilidade(int id, [FromBody] Habilidade habilidade)
    {
        var habilidadeExistente = await _context.Habilidades.FindAsync(id);
        if (habilidadeExistente == null) return NotFound("Habilidade não encontrada");

        habilidadeExistente.Nome = habilidade.Nome;
        habilidadeExistente.Descricao = habilidade.Descricao;
        habilidadeExistente.Dano = habilidade.Dano;
        habilidadeExistente.PersonagemId = habilidade.PersonagemId;

        await _context.SaveChangesAsync();
        return Ok(habilidadeExistente);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteHabilidade(int id)
    {
        var habilidadeExistente = await _context.Habilidades.FindAsync(id);

        if (habilidadeExistente == null)
            return NotFound("Habilidade não encontrada");

        _context.Habilidades.Remove(habilidadeExistente);

        await _context.SaveChangesAsync();
        return Ok("Habilidade removida com sucesso");
    }
}
