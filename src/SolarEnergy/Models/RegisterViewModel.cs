using System.ComponentModel.DataAnnotations;

namespace SolarEnergy.Models
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "O nome completo é obrigatório")]
        [Display(Name = "Nome Completo")]
        [StringLength(100, ErrorMessage = "O nome deve ter no máximo 100 caracteres")]
        public string FullName { get; set; } = string.Empty;


       // [Required(ErrorMessage = "A razão social é obrigatória")]
        [Display(Name = "Razão Social")]
        [StringLength(120, ErrorMessage = "A razão social deve ter no máximo 120 caracteres")]
        public string? CompanyLegalName { get; set; }


      //  [Required(ErrorMessage = "O nome fantasia é obrigatório")]
        [Display(Name = "Nome Fantasia")]
        [StringLength(120, ErrorMessage = "O nome fantasia deve ter no máximo 120 caracteres")]
        public string? CompanyTradeName { get; set; }


        //[Required(ErrorMessage = "O CPF é obrigatório")]
        [Display(Name = "CPF")]
        [RegularExpression(@"^\d{3}\.\d{3}\.\d{3}-\d{2}$", ErrorMessage = "CPF deve estar no formato 000.000.000-00")]
        public string? CPF { get; set; }


       // [Required(ErrorMessage = "O CNPJ é obrigatório")]
        [Display(Name = "CNPJ")]
        [RegularExpression(@"^\d{2}\.\d{3}\.\d{3}/\d{4}-\d{2}$", ErrorMessage = "CNPJ deve estar no formato 00.000.000/0000-00")]
        public string? CNPJ { get; set; }
        
        [Display(Name = "Inscrição Estadual")]
        [StringLength(30, ErrorMessage = "A inscrição estadual deve ter no máximo 30 caracteres")]
        public string? StateRegistration { get; set; }

        [Required(ErrorMessage = "O e-mail é obrigatório")]
        [EmailAddress(ErrorMessage = "E-mail inválido")]
        [Display(Name = "E-mail")]
        public string Email { get; set; } = string.Empty;


       // [Required(ErrorMessage = "O telefone é obrigatório")]
        [Display(Name = "Telefone")]
        [RegularExpression(@"^\(?\d{2}\)?\s?\d{4,5}-?\d{4}$", ErrorMessage = "Telefone deve estar no formato (00) 00000-0000")]
        public string? Phone { get; set; }


       // [Required(ErrorMessage = "O telefone comercial é obrigatório")]
        [Display(Name = "Telefone Comercial")]
        [RegularExpression(@"^\(?\d{2}\)?\s?\d{4,5}-?\d{4}$", ErrorMessage = "Telefone deve estar no formato (00) 00000-0000")]
        public string? CompanyPhone { get; set; }


        //[Required(ErrorMessage = "O site da empresa é obrigatório")]
        [Display(Name = "Site da Empresa")]
        [Url(ErrorMessage = "Informe um endereço de site válido")]
        public string? CompanyWebsite { get; set; }

        [Display(Name = "Descrição da Empresa")]
        [StringLength(500, ErrorMessage = "A descrição deve ter no máximo 500 caracteres")]
        public string? CompanyDescription { get; set; }


      //  [Required(ErrorMessage = "O nome do responsável é obrigatório")]
        [Display(Name = "Nome do Responsável")]
        [StringLength(100, ErrorMessage = "O nome do responsável deve ter no máximo 100 caracteres")]
        public string? ResponsibleName { get; set; }


      //  [Required(ErrorMessage = "O CPF do responsável é obrigatório")]
        [Display(Name = "CPF do Responsável")]
        [RegularExpression(@"^\d{3}\.\d{3}\.\d{3}-\d{2}$", ErrorMessage = "CPF deve estar no formato 000.000.000-00")]
        public string? ResponsibleCPF { get; set; }

        [Required(ErrorMessage = "A senha é obrigatória")]
        [StringLength(100, ErrorMessage = "A senha deve ter pelo menos {2} caracteres", MinimumLength = 8)]
        [DataType(DataType.Password)]
        [Display(Name = "Senha")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "A confirmação de senha é obrigatória")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirmar Senha")]
        [Compare("Password", ErrorMessage = "As senhas não conferem")]
        public string ConfirmPassword { get; set; } = string.Empty;

        [MustBeTrue(ErrorMessage = "Você deve aceitar os termos de uso")]
        [Display(Name = "Aceito os Termos de Uso e Política de Privacidade")]
        public bool AcceptTerms { get; set; }

        [Display(Name = "Tipo de Usuário")]
        public UserType UserType { get; set; } = UserType.Client;
    }

    public class MustBeTrueAttribute : ValidationAttribute
    {
        public override bool IsValid(object? value)
        {
            return value is bool b && b;
        }
    }


}


