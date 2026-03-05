using System.ComponentModel.DataAnnotations;

namespace API.Biblioteca.Models
{
    public class Genero
    {
        //Id do da classe deve ser o nome da classe + "Id" para o Entity Framework reconhecer como chave primária
        public Guid GeneroId { get; set; }

        [Required] // O nome do gênero é obrigatório
        public string? Nome { get; set; }

        // Propriedade de navegação para a relação muitos-para-muitos com Livro
        public ICollection<Livro>? Livros { get; set; }
    }
}
