using System.ComponentModel.DataAnnotations;
using GeoMaster_api.Interfaces;

namespace GeoMaster_api.Models
{
    public class Circulo : ICalculos2D
    {
        [Range(0.0001, double.MaxValue, ErrorMessage = "O raio deve ser maior que zero.")]
        public double raio;

        public double CalcularArea()
        {
            return Math.PI * raio * raio;
        }

        public double CalcularPerimetro()
        {
            return 2 * Math.PI * raio;
        }
    }
}