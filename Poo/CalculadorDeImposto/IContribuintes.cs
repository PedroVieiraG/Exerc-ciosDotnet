namespace CalcularImpostos.interfaces
{
    public interface IContribuintes
    {
        string Nome { get; set; }
        double RendaBruta { get; set; }
        double CalcularImposto();
    }
}