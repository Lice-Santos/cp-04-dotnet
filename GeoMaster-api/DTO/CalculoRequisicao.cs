using System.ComponentModel.DataAnnotations;

namespace GeoMaster_api.DTO
{
    public class CalculoRequisicao
    {
        [Required(ErrorMessage = "O tipo da forma é obrigatório.")]
        public string Tipo { get; set; } = string.Empty;

        // As propriedades agora são nulas
        public double? Raio { get; set; }
        public double? Largura { get; set; }
        public double? Altura { get; set; }
    }
}