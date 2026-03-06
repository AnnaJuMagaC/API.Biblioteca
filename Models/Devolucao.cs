namespace API.Biblioteca.Models
{
    public class Devolucao
    {
        public Guid DevolucaoId { get; set; }
        public DateTime DataDevolucao { get; set; } = DateTime.Now;
        public bool? Atrasado { get; set; } = false;

        //Chave estrangeira para empréstimo
        public Guid EmprestimoId { get; set; }
        // Propriedade de navegação para o empréstimo
        public Emprestimo? Emprestimo { get; set; }
    }
}
