using System.ComponentModel.DataAnnotations;

namespace LavoCar.Models
{
    public class Cliente
    {
        [Key]
        public long ClienteId { get; set; }

        [Required]
        public string? Nome { get; set; }

        [Required]
        [StringLength(20)]
        [RegularExpression(
            @"^\d{3}\.\d{3}\.\d{3}-\d{2}$",
            ErrorMessage = "Digite o CPF no formato 000.000.000-00.")]
        public string CPF { get; set; } = string.Empty;

        [Required]
        [RegularExpression(
            @"^\d{11}$",
            ErrorMessage = "Digite um telefone com 11 dígitos.")]
        public string Telefone { get; set; } = string.Empty;

        [EmailAddress]
        [StringLength(100)]
        public string? Email { get; set; }

        public ICollection<Veiculo> Veiculos { get; set; } = new List<Veiculo>();
    }
}