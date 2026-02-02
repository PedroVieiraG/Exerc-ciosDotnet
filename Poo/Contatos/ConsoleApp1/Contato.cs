namespace Contatos
{
    public class Contato
    {
        private static int contador = 0;
        string Nome { get; set; }
        string Telefone { get; set; }
        public int Identificador { get; set; }

        public Contato(string nome, string telefone)
        {
            Nome = nome;
            Telefone = telefone;
            contador++;
            Identificador = contador;
        }

        public override string ToString()
        {
            return $"ID: {Identificador}, Nome: {Nome}, Telefone: {Telefone}";
        }
    }

}