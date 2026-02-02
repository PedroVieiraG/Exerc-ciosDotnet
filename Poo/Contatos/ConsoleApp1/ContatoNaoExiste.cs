public class ContatoNaoExiste: Exception 
{
    public ContatoNaoExiste(string nome) : base($"Erro: o contato '{nome}' não foi encontrado.")
    {
    }
    public class AgendaCheiaException : Exception
    {
        public AgendaCheiaException() : base("Erro: A agenda está cheia. Não é possível adicionar mais contatos.")
        {
        }
    }

}
