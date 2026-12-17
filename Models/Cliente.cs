using System;
using System.ComponentModel.DataAnnotations;

namespace CadastroPessoas.Models
{
    public class Cliente
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Informe o nome do cliente.")]
        [StringLength(150, MinimumLength = 2, ErrorMessage = "O nome deve ter entre {2} e {1} caracteres.")]
        [Display(Name = "Nome")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "Informe a data de nascimento.")]
        [DataType(DataType.Date)]
        [Display(Name = "Data de nascimento")]
        public DateTime DataNascimento { get; set; }

        [Required(ErrorMessage = "Informe o RG.")]
        [StringLength(20, MinimumLength = 5, ErrorMessage = "O RG deve ter entre {2} e {1} caracteres.")]
        [Display(Name = "RG")]
        public string RG { get; set; } = string.Empty;

        [Required(ErrorMessage = "Informe o CPF.")]
        [StringLength(14, MinimumLength = 11, ErrorMessage = "O CPF deve ter entre {2} e {1} caracteres.")]
        [Display(Name = "CPF")]
        public string CPF { get; set; } = string.Empty;

        [Required(ErrorMessage = "Informe o logradouro.")]
        [StringLength(150, ErrorMessage = "O logradouro deve ter no máximo {1} caracteres.")]
        [Display(Name = "Logradouro")]
        public string Logradouro { get; set; } = string.Empty;

        [Required(ErrorMessage = "Informe o bairro.")]
        [StringLength(100, ErrorMessage = "O bairro deve ter no máximo {1} caracteres.")]
        [Display(Name = "Bairro")]
        public string Bairro { get; set; } = string.Empty;

        [Required(ErrorMessage = "Informe a cidade.")]
        [StringLength(100, ErrorMessage = "A cidade deve ter no máximo {1} caracteres.")]
        [Display(Name = "Cidade")]
        public string Cidade { get; set; } = string.Empty;

        [StringLength(100, ErrorMessage = "O complemento deve ter no máximo {1} caracteres.")]
        [Display(Name = "Complemento")]
        public string Complemento { get; set; } = string.Empty;

        [Required(ErrorMessage = "Informe a UF.")]
        [StringLength(2, MinimumLength = 2, ErrorMessage = "A UF deve conter exatamente 2 caracteres.")]
        [Display(Name = "UF")]
        public string UF { get; set; } = string.Empty;

        [Required(ErrorMessage = "Informe o CEP.")]
        [StringLength(9, MinimumLength = 8, ErrorMessage = "O CEP deve conter 8 dígitos, com ou sem hífen.")]
        [Display(Name = "CEP")]
        public string CEP { get; set; } = string.Empty;

        [Required(ErrorMessage = "O estado civil é obrigatório.")]
        [EnumDataType(typeof(EstadoCivil), ErrorMessage = "Estado civil inválido.")]
        [Display(Name = "Estado civil")]
        public EstadoCivil EstadoCivil { get; set; }

        [StringLength(150, ErrorMessage = "O nome do pai deve ter no máximo {1} caracteres.")]
        [Display(Name = "Nome do pai")]
        public string NomePai { get; set; } = string.Empty;

        [StringLength(150, ErrorMessage = "O nome da mãe deve ter no máximo {1} caracteres.")]
        [Display(Name = "Nome da mãe")]
        public string NomeMae { get; set; } = string.Empty;
    }

    public enum EstadoCivil
    {
        Casado,
        Solteiro,
        Divorciado,
        Viuvo
    }
}
