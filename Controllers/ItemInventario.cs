using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Projeto.Data;
using Projeto.Models;

namespace Projeto.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ItemInventarioController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ItemInventarioController(AppDbContext context)
        {
            _context = context;
        }

        // CREATE - adicionar um item
        [HttpPost]
        public async Task<ActionResult<ItemInventario>> AddItemInventario(ItemInventario item)
        {
            _context.ItensInventario.Add(item);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetItemInventarioById), new { id = item.Id }, item);
        }

        // CREATE - adicionar múltiplos itens
        [HttpPost("multiple")]
        public async Task<ActionResult<IEnumerable<ItemInventario>>> AddItensInventario(List<ItemInventario> itens)
        {
            _context.ItensInventario.AddRange(itens);
            await _context.SaveChangesAsync();
            return Ok(itens);
        }

        // READ - listar todos os itens
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ItemInventario>>> GetItensInventario()
        {
            var itens = await _context.ItensInventario.ToListAsync();
            return Ok(itens);
        }

        // READ - buscar por ID
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetItemInventarioById(int id)
        {
            var item = await _context.ItensInventario.FindAsync(id);
            if (item == null)
                return NotFound("Item não encontrado");
            return Ok(item);
        }

        // READ - buscar última entrada
        [HttpGet("ultimo")]
        public async Task<IActionResult> GetUltimoItemInventario()
        {
            var ultimo = await _context.ItensInventario
                .OrderByDescending(i => i.Id)
                .FirstOrDefaultAsync();
            if (ultimo == null)
                return NotFound("Nenhum item encontrado");
            return Ok(ultimo);
        }

        // UPDATE - atualizar item
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateItemInventario(int id, [FromBody] ItemInventario item)
        {
            var itemExistente = await _context.ItensInventario.FindAsync(id);
            if (itemExistente == null)
                return NotFound("Item não encontrado");

            itemExistente.Nome = item.Nome;
            itemExistente.Quantidade = item.Quantidade;
            itemExistente.PersonagemId = item.PersonagemId;

            await _context.SaveChangesAsync();
            return Ok(itemExistente);
        }

        // DELETE - remover item
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteItemInventario(int id)
        {
            var itemExistente = await _context.ItensInventario.FindAsync(id);
            if (itemExistente == null)
                return NotFound("Item não encontrado");

            _context.ItensInventario.Remove(itemExistente);
            await _context.SaveChangesAsync();
            return Ok("Item removido com sucesso");
        }
    }
}
