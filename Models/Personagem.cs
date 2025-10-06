
using System.ComponentModel.DataAnnotations.Schema;
namespace Projeto.Models
{
    [Table("Personagens")]
    public class Personagem
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public int Idade { get; set; }
        public string Classe { get; set; }
        public int Nivel { get; set; }

        // Relacionamentos
        public virtual ICollection<Habilidade> Habilidades { get; set; }
        public virtual ICollection<ItemInventario> Inventario { get; set; }
}

}