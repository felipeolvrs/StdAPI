using Projeto.Models;
using Microsoft.EntityFrameworkCore;

namespace Projeto.Data
{
    public static class DbInitializer
    {
        public static async Task InitializeAsync(AppDbContext context)
        {
            await context.Database.EnsureCreatedAsync();

            if (await context.Personagens.AnyAsync())
                return; // Já tem dados

            var personagens = new Personagem[]
            {
                new Personagem { Nome = "Luna", Idade = 25, Classe = "Maga", Nivel = 12 },
                new Personagem { Nome = "Thorin", Idade = 40, Classe = "Guerreiro", Nivel = 15 }
            };

            await context.Personagens.AddRangeAsync(personagens);
            await context.SaveChangesAsync();

            var habilidades = new Habilidade[]
            {
                new Habilidade { Nome = "Bola de Fogo", Descricao = "Ataque mágico", Dano = 50, PersonagemId = personagens[0].Id },
                new Habilidade { Nome = "Escudo", Descricao = "Defesa poderosa", Dano = 0, PersonagemId = personagens[1].Id }
            };
            await context.Habilidades.AddRangeAsync(habilidades);

            var inventario = new ItemInventario[]
            {
                new ItemInventario { Nome = "Poção de Vida", Quantidade = 3, PersonagemId = personagens[0].Id },
                new ItemInventario { Nome = "Espada", Quantidade = 1, PersonagemId = personagens[1].Id }
            };
            await context.ItensInventario.AddRangeAsync(inventario);

            await context.SaveChangesAsync();
        }
    }
}
