using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LavoCar.Models
{
    public class Veiculo
    {
        [Key]
        public long VeiculoId { get; set; }

        [Required]
        public string? CodCarro { get; set; }

        [Required]
        public string? Modelo { get; set; }

        [Required]
        public string? Placa { get; set; }

        [Required]
        public long ClienteId { get; set; }

        [ForeignKey("ClienteId")]
        public Cliente? Cliente { get; set; }

        public ICollection<Lavagem> Lavagens { get; set; }
    }
}