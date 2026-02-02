using System;
using System.Collections.Generic;
using System.Text;

namespace GeometriaApp
{
    public abstract class FiguraGeometrica
    {
        public string Nome { get; set; }
        public string Cor { get; set; }

        public FiguraGeometrica(string nome, string cor)
        {
            this.Nome = nome;
            this.Cor = cor;
        }
    }

    public abstract class Figura2D : FiguraGeometrica 
    { 
        public Figura2D(string nome, string cor) : base(nome, cor) {}
    }
    public abstract class Figura3D : FiguraGeometrica
    {
        public Figura3D(string nome, string cor) : base(nome, cor) { }
    }

    public class Circulo : Figura2D, IDimensaoSuperficial
    {
        public double Raio { get; set; }
        public Circulo(string cor, double raio) : base("Círculo", cor) => Raio = raio;
        public double CalcularArea() => Math.PI * Math.Pow(Raio, 2);
    }

    public class Quadrado : Figura2D, IDimensaoSuperficial
    {
        public double Lado { get; set; }
        public Quadrado(string cor, double lado) : base("Quadrado", cor) => Lado = lado;
        public double CalcularArea() => Math.Pow(Lado, 2);
    }

    public class Triangulo : Figura2D, IDimensaoSuperficial
    {
        public double Base { get; set; }
        public double Altura { get; set; }
        public Triangulo(string cor, double pbase, double altura) : base("Triângulo", cor)
        {
            Base = pbase;
            Altura = altura;
        }

        public double CalcularArea() => (Base * Altura) / 2;
    }

    public class Cubo : Figura3D, IDimensaoSuperficial, IDimensaoVolumetrica
    {
        public double Lado { get; set; }
        public Cubo(string cor, double lado) : base("Cubo", cor) => Lado = lado;

        public double CalcularArea() => 6 * Math.Pow(Lado, 2);
        public double CalcularVolume() => Math.Pow(Lado, 3);
    }

    public class Cilindro : Figura3D, IDimensaoSuperficial, IDimensaoVolumetrica
    {
        public double Raio { get; set; }
        public double Altura { get; set; }
        public Cilindro(string cor, double raio, double altura) : base("Cilindro", cor)
        {
            Raio = raio;
            Altura = altura;
        }

        public double CalcularArea() => (2 * Math.PI * Raio * (Raio + Altura));
        public double CalcularVolume() => Math.PI * Math.Pow(Raio, 2) * Altura;
    }

    public class Piramide : Figura3D, IDimensaoSuperficial, IDimensaoVolumetrica
    {
        public double LadoBase { get; set; }
        public double Altura { get; set; }
        public double Apotema { get; set; } 
        public Piramide(string cor, double ladoBase, double altura, double apotema) : base("Pirâmide", cor)
        {
            LadoBase = ladoBase;
            Altura = altura;
            Apotema = apotema;
        }

        public double CalcularArea()
        {
            double areaBase = Math.Pow(LadoBase, 2);
            double areaLateral = 4 * ((LadoBase * Apotema) / 2);
            return areaBase + areaLateral;
        }

        public double CalcularVolume() => (Math.Pow(LadoBase, 2) * Altura) / 3;
    }
}
