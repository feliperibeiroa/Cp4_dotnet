
using CalculadoraApplication.Models.Interfaces;

namespace CalculadoraApplication.Models
{
    public class Circulo : ICalculos2D
    {
        public double Raio { get; set; }

        public Circulo(double raio)
        {
            if (raio <= 0) throw new ArgumentException("O raio deve ser maior que zero.");
            Raio = raio;
        }

        public double CalcularArea()
        {
            return Math.PI * Math.Pow(Raio, 2);
        }

        public double CalcularPerimetro()
        {
            return 2 * Math.PI * Raio;
        }
    }
}
