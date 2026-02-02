using System;
using System.Collections.Generic;
using GeometriaApp;

class Program
{
    static void Main()
    {
        List<FiguraGeometrica> figuras = new List<FiguraGeometrica>();
        bool rodando = true;

        while (rodando)
        {
            Console.WriteLine("\n--- Calculadora de Figuras Geométricas ---");
            Console.WriteLine("1. Círculo");
            Console.WriteLine("2. Quadrado");
            Console.WriteLine("3. Cubo");
            Console.WriteLine("0. Sair e Mostrar Resultados");
            Console.Write("Escolha uma opção: ");

            string opcao = Console.ReadLine();

            if (opcao == "0") { rodando = false; break; }

            Console.Write("Digite a cor da figura: ");
            string cor = Console.ReadLine();

            switch (opcao)
            {
                case "1":
                    Console.Write("Digite o raio do círculo: ");
                    double raio = double.Parse(Console.ReadLine());
                    figuras.Add(new Circulo(cor, raio));
                    break;

                case "2":
                    Console.Write("Digite o lado do quadrado: ");
                    double lado = double.Parse(Console.ReadLine());
                    figuras.Add(new Quadrado(cor, lado));
                    break;

                case "3":
                    Console.Write("Digite o lado do cubo: ");
                    double ladoCubo = double.Parse(Console.ReadLine());
                    figuras.Add(new Cubo(cor, ladoCubo));
                    break;

                default:
                    Console.WriteLine("Opção inválida!");
                    continue;
            }
            Console.WriteLine("Figura adicionada com sucesso!");
        }

        ExibirResultados(figuras);
    }

    static void ExibirResultados(List<FiguraGeometrica> lista)
    {
        Console.WriteLine("\n--- Resultados Finais ---");
        foreach (var f in lista)
        {
            Console.WriteLine($"\nFigura: {f.Nome} ({f.Cor})");

            if (f is IDimensaoSuperficial fArea)
                Console.WriteLine($"- Área: {fArea.CalcularArea():F2}");

            if (f is IDimensaoVolumetrica fVol)
                Console.WriteLine($"- Volume: {fVol.CalcularVolume():F2}");
        }
    }
}