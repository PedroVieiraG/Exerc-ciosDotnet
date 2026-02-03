using CalcularImpostos.interfaces;

namespace CalcularImpostos
{
    public class PessoaFisica: IContribuintes
    {
        public string Nome {get; set; }
        public double RendaBruta {get; set; }

        public PessoaFisica(string nome, double rendaBruta)
        {
        Nome = nome;
        RendaBruta = rendaBruta;
        }
        public double CalcularImposto()
        {
            if (RendaBruta <= 1400.00) return 0;
            if (RendaBruta <= 2100.00) return (RendaBruta * 0.10) - 100.00;
            if (RendaBruta <= 2800.00) return (RendaBruta * 0.15) - 270.00;
            if (RendaBruta <= 3600.00) return (RendaBruta * 0.25) - 500.00;
        
            return (RendaBruta * 0.30) - 700.00;
        }
    } 

    public class PessoaJuridica: IContribuintes
    {
        public string Nome {get; set; }
        public double RendaBruta {get; set; }
        public PessoaJuridica(string nome, double rendaBruta)
        {
            Nome = nome;
            RendaBruta = rendaBruta;
        }
        public double CalcularImposto()
        {
            return RendaBruta * 0.10;
        }
    }
}