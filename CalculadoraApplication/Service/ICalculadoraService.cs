using CalculadoraApplication.Models.Interfaces;

namespace CalculadoraApplication.Service


{
    public interface ICalculadoraService
    {
        double CalcularArea(ICalculos2D forma);
        double CalcularPerimetro(ICalculos2D forma);
        double CalcularVolume(ICalculos3D forma);

    }
}
