namespace GeoMaster_api.Interfaces
{
    public interface ICalculadoraService
    {
        public double CalcularArea(ICalculos2D forma);

        public double CalcularPerimetro(ICalculos2D forma);

        public double CalcularVolume(ICalculos3D forma);

        public double CalcularAreaSuperficial(ICalculos3D forma);
    }
}
