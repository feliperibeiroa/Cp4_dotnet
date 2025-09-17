

using CalculadoraApplication.Models.Interfaces;

namespace CalculadoraApplication.Service
{
    public class CalculadoraService : ICalculadoraService
    {

        public double CalcularArea(ICalculos2D forma)
        {
            return forma.CalcularArea();
        }
        public double CalcularPerimetro(ICalculos2D forma)
        {
            return forma.CalcularPerimetro();
        }
        public double CalcularVolume(ICalculos3D forma)
        {
            return forma.CalcularVolume();
        }

    }
}
