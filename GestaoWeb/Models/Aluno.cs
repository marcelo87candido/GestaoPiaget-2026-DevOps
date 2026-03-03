namespace GestaoWeb.Models
{
    public class Aluno : Base
    {


        public string? Nome { get; set; }
        public string? Telefone { get; set; }
        public string? Email { get; set; }
        public decimal Notas { get; set; }


        //public Aluno(string? nome, string? telefone, string? email, decimal notas)
        //{
        //    Nome = nome;
        //    Telefone = telefone;
        //    Email = email;
        //    Notas = notas;
        //}

    }
}
