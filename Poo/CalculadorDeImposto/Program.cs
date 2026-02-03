using CalcularImpostos.interfaces;

namespace CalcularImpostos
{
    class Program
    {
        static void Main(string[] args)
        {
        //    PessoaFisica pessoaFisica = new PessoaFisica("Carlos Oliveira", 1400.89);
        //    PessoaFisica pessoaFisica2 = new PessoaFisica("Ana Silva", 3000.00);
        //    PessoaFisica pessoaFisica3 = new PessoaFisica("Marcos Pereira", 5000.00);

        //    PessoaJuridica pessoaJuridica = new PessoaJuridica("Empresa X", 10000.00);
        //    PessoaJuridica pessoaJuridica2 = new PessoaJuridica("Empresa Y", 50000.00);
        //    PessoaJuridica pessoaJuridica3 = new PessoaJuridica("Empresa Z", 100000.00);

        //    Console.WriteLine($"{pessoaFisica.Nome} deve pagar R$ {pessoaFisica.CalcularImposto():F2} de imposto.");
        //    Console.WriteLine($"{pessoaFisica2.Nome} deve pagar R$ {pessoaFisica2.CalcularImposto():F2} de imposto.");
        //    Console.WriteLine($"{pessoaFisica3.Nome} deve pagar R$ {pessoaFisica3.CalcularImposto():F2} de imposto.");
        //    Console.WriteLine($"{pessoaJuridica.Nome} deve pagar R$ {pessoaJuridica.CalcularImposto():F2} de imposto.");
        //    Console.WriteLine($"{pessoaJuridica2.Nome} deve pagar R$ {pessoaJuridica2.CalcularImposto():F2} de imposto.");
        //    Console.WriteLine($"{pessoaJuridica3.Nome} deve pagar R$ {pessoaJuridica3.CalcularImposto():F2} de imposto.");

        List<IContribuintes> contribuintes = new List<IContribuintes>();
        contribuintes.Add (new PessoaFisica("Carlos Oliveira", 1400.89));
        contribuintes.Add (new PessoaFisica("Ana Silva", 3000.00));
        contribuintes.Add (new PessoaFisica("Marcos Pereira", 5000.00));
        contribuintes.Add (new PessoaJuridica("Empresa X", 10000.00));
        contribuintes.Add (new PessoaJuridica("Empresa Y", 50000.00));
        contribuintes.Add (new PessoaJuridica("Empresa Z", 100000.00));
        foreach (IContribuintes c in contribuintes)
        {
            Console.WriteLine($"{c.Nome} deve pagar R$ {c.CalcularImposto():F2} de imposto.");
        }
        }
    }
}
