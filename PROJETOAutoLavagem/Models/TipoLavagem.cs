using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LavoCar.Models
{
    public class TipoLavagem
    {
        [Key]
        public long TipoLavagemId { get; set; }

        [Required]
        public string? DescTipoLav { get; set; }

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal? ValorLav { get; set; }

        public ICollection<Lavagem> Lavagens { get; set; }
    }
}