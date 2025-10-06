using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Projeto.Data;
using Projeto.Models;

namespace Projeto.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PersonagensController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PersonagensController(AppDbContext context)
        {
            _context = context;
        }

        // -------------------------------
        // CREATE
        // -------------------------------
        [HttpPost]
        public async Task<ActionResult<Personagem>> AddPersonagem(Personagem personagem)
        {
            _context.Personagens.Add(personagem);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetPersonagemById), new { id = personagem.Id }, personagem);
        }

        [HttpPost("multiple")]
        public async Task<ActionResult<IEnumerable<Personagem>>> AddPersonagens(List<Personagem> personagens)
        {
            _context.Personagens.AddRange(personagens);
            await _context.SaveChangesAsync();
            return Ok(personagens);
        }

        // -------------------------------
        // READ
        // -------------------------------
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Personagem>>> GetPersonagens()
        {
            var personagens = await _context.Personagens.ToListAsync();
            return Ok(personagens);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetPersonagemById(int id)
        {
            var personagem = await _context.Personagens.FindAsync(id);

            if (personagem == null)
                return NotFound("Personagem não encontrado");

            return Ok(personagem);
        }

        [HttpGet("ultimo")]
        public async Task<IActionResult> GetUltimoPersonagem()
        {
            var ultimo = await _context.Personagens
                .OrderByDescending(p => p.Id)
                .FirstOrDefaultAsync();

            if (ultimo == null)
                return NotFound("Nenhum personagem cadastrado");

            return Ok(ultimo);
        }


        //Completo

        [HttpGet("completo")]
        public async Task<ActionResult<IEnumerable<Personagem>>> GetPersonagensCompletos()
        {
            var personagens = await _context.Personagens
                .Include(p => p.Habilidades)
                .Include(p => p.Inventario)
                .ToListAsync();

            if (personagens == null || personagens.Count == 0)
                return NotFound("Nenhum personagem cadastrado");

            return Ok(personagens);
        }

        [HttpGet("{id:int}/completo")]
        public async Task<ActionResult<Personagem>> GetPersonagemCompletoById(int id)
        {
            var personagem = await _context.Personagens
                .Include(p => p.Habilidades)
                .Include(p => p.Inventario)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (personagem == null)
                return NotFound("Personagem não encontrado");

            return Ok(personagem);
        }

        [HttpGet("ultimo/completo")]
        public async Task<ActionResult<Personagem>> GetUltimoPersonagemCompleto()
        {
            var personagem = await _context.Personagens
                .Include(p => p.Habilidades)
                .Include(p => p.Inventario)
                .OrderByDescending(p => p.Id)
                .FirstOrDefaultAsync();

            if (personagem == null)
                return NotFound("Nenhum personagem cadastrado");

            return Ok(personagem);
        }

        // -------------------------------
        // UPDATE
        // -------------------------------
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdatePersonagem(int id, [FromBody] Personagem personagem)
        {
            var personagemExistente = await _context.Personagens.FindAsync(id);

            if (personagemExistente == null)
                return NotFound("Personagem não encontrado");

            personagemExistente.Nome = personagem.Nome;
            personagemExistente.Idade = personagem.Idade;
            personagemExistente.Classe = personagem.Classe;
            personagemExistente.Nivel = personagem.Nivel;

            await _context.SaveChangesAsync();

            return Ok(personagemExistente);
        }

        // -------------------------------
        // Delete
        // -------------------------------

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeletePersonagem(int id)
        {
            var personagemExistente = await _context.Personagens.FindAsync(id);

            if (personagemExistente == null)
                return NotFound("Personagem não encontrado");

            _context.Remove(personagemExistente);
            await _context.SaveChangesAsync();

            return Ok("Personagem removido com sucesso");

        }

    }
}
