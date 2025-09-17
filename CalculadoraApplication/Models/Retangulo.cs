

using CalculadoraApplication.Models.Interfaces;

namespace CalculadoraApplication.Models
{
    public class Retangulo : ICalculos2D
    {
        public double Largura { get; set; }
        public double Altura { get; set; }

        public Retangulo(double largura, double altura)
        {
            if (largura <= 0 || altura <= 0)
                throw new ArgumentException("Largura e altura devem ser maiores que zero.");

            Largura = largura;
            Altura = altura;
        }

        public double CalcularArea()
        {
            return Largura * Altura;
        }

        public double CalcularPerimetro()
        {
            return 2 * (Largura + Altura);
        }
    }
}
