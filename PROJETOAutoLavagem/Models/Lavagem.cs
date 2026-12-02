using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LavoCar.Models
{
    public class Lavagem
    {
        [Key]
        public long LavagemId { get; set; }

        [Required]
        public DateTime DataLavagem { get; set; }

        [Required]
        public long VeiculoId { get; set; }

        [ForeignKey("VeiculoId")]
        public Veiculo Veiculo { get; set; }

        [Required]
        public long TipoLavagemId { get; set; }

        [ForeignKey("TipoLavagemId")]
        public TipoLavagem TipoLavagem { get; set; }
    }
}