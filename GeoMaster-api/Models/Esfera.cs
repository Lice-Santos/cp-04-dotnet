using System.ComponentModel.DataAnnotations;
using GeoMaster_api.Interfaces;

namespace GeoMaster_api.Models
{
    public class Esfera : ICalculos3D
    {
        [Range(0.0001, double.MaxValue, ErrorMessage = "O raio deve ser maior que zero.")]
        public double Raio;

        public double CalcularAreaSuperficial()
        {
            return 4 * Math.PI * Math.Pow(Raio, 2);
        }

        public double CalcularVolume()
        {
            return (4.0 / 3.0) * Math.PI * Math.Pow(Raio, 3);
        }
    }
}