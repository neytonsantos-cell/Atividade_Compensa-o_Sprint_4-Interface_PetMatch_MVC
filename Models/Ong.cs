using System.ComponentModel.DataAnnotations;

namespace PetMatch.Models
{
    public class Ong
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome da ONG é obrigatório.")]
        [StringLength(150)]
        public string Nome { get; set; } = string.Empty;

        [StringLength(18)]
        public string? Cnpj { get; set; }

        [StringLength(20)]
        public string? Telefone { get; set; }

        [StringLength(150)]
        public string? Email { get; set; }

        [StringLength(100)]
        public string? Cidade { get; set; }

        public bool Ativa { get; set; } = true;

        // Relacionamento: Uma ONG possui vários animais
        public ICollection<Animal>? Animais { get; set; }
    }
}