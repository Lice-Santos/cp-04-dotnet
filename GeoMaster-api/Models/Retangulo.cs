using System.ComponentModel.DataAnnotations;
using GeoMaster_api.Interfaces;

namespace GeoMaster_api.Models
{
    public class Retangulo : ICalculos2D
    {
        [Range(0.0001, double.MaxValue, ErrorMessage = "A largura deve ser maior que zero.")]
        public double Largura;

        [Range(0.0001, double.MaxValue, ErrorMessage = "A altura deve ser maior que zero.")]
        public double Altura;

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