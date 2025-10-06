using System.Text.Json.Serialization;

namespace Projeto.Models
{
    public class ItemInventario
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public int Quantidade { get; set; }

        // Relacionamento

        public int PersonagemId { get; set; }
    [JsonIgnore]   // Evita o ciclo infinito
    public Personagem Personagem { get; set; }
    }
}