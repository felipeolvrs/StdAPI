using System.Text.Json.Serialization;

namespace Projeto.Models
{
    public class Habilidade
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Descricao { get; set; }
        public int Dano { get; set; }

        // Relacionamento

        public int PersonagemId { get; set; }
    [JsonIgnore]
    public Personagem Personagem { get; set; }  // evita o ciclo
    }
}