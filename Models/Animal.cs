using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PetMatch.Models
{
    public class Animal
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome do animal é obrigatório.")]
        [StringLength(100, ErrorMessage = "O nome deve ter no máximo 100 caracteres.")]
        [Display(Name = "Nome do Animal")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "Selecione a espécie.")]
        [StringLength(50)]
        [Display(Name = "Espécie")]
        public string Especie { get; set; } = string.Empty;

        [Required(ErrorMessage = "Informe a raça do animal.")]
        [StringLength(100)]
        [Display(Name = "Raça")]
        public string Raca { get; set; } = string.Empty;

        [Required(ErrorMessage = "Selecione o sexo.")]
        [StringLength(20)]
        public string Sexo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Selecione o porte.")]
        [StringLength(20)]
        public string Porte { get; set; } = string.Empty;

        [Required(ErrorMessage = "Selecione a faixa etária.")]
        [StringLength(30)]
        [Display(Name = "Faixa Etária")]
        public string FaixaEtaria { get; set; } = string.Empty;

        [StringLength(500)]
        [Display(Name = "Foto do Animal")]
        public string? FotoUrl { get; set; }

        // Propriedade auxiliar (não vai para o banco) para receber o upload da foto no formulário
        [NotMapped]
        [Display(Name = "Enviar Foto")]
        public IFormFile? FotoUpload { get; set; }

        // Saúde e Comportamento
        public bool Vacinado { get; set; }
        public bool Castrado { get; set; }
        public bool Vermifugado { get; set; }

        [Display(Name = "Possui deficiência")]
        public bool PossuiDeficiencia { get; set; }

        [Display(Name = "Observações e Temperamento")]
        public string? Observacoes { get; set; }

        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "Disponível";

        public DateTime DataCadastro { get; set; } = DateTime.Now;

        // Chave Estrangeira para ONG Responsável
        [Required(ErrorMessage = "Selecione a ONG responsável.")]
        [Display(Name = "ONG Responsável")]
        public int OngId { get; set; }

        [ForeignKey("OngId")]
        public Ong? Ong { get; set; }
    }
}