namespace API.Biblioteca.Models
{
    public class EmprestimoLivro
    {
        public Guid EmprestimoLivroId { get; set; }

        //Chave estrangeira para empréstimo
        public Guid EmprestimoId { get; set; }
        // Propriedade de navegação para o livro
        public Emprestimo? Emprestimo { get; set; }


        //Chave estrangeira para empréstimo
        public Guid LivroId { get; set; }
        // Propriedade de navegação para o livro
        public Livro? Livro { get; set; }
    }
}
