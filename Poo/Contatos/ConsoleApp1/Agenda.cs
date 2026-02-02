using System;
using System.Collections.Generic;
using System.Text;
using static ContatoNaoExiste;

namespace Contatos
{
    public class Agenda
    {
        private Contato[] contatos;
        private int quantideContatos = 0;

        public Agenda(int capacidade)
        {
            contatos = new Contato[capacidade];
        }
        public void AdicionarContato(Contato pcontato)
        {
            if (quantideContatos >= contatos.Length)
                throw new AgendaCheiaException();

            contatos[quantideContatos] = pcontato;
            quantideContatos++;
            Console.WriteLine("Contato adicionado com sucesso!");
        }
        public Contato ConsultarContato(string nome)
        {
            for (int i = 0; i < quantideContatos; i++)
            {
                if (contatos[i].ToString().Contains(nome))
                {
                    return contatos[i];
                }
            }
            throw new(nome);
        }
    }
}
