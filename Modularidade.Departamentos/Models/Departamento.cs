using System.ComponentModel.DataAnnotations;

namespace Modularidade.Departamentos.Models
{
    public class Departamento
    {
        public long DepartamentoID { get; set; }

        [Display(Name = "Nome do Departamento")]
        public string Nome { get; set; } = string.Empty;

        [Display(Name = "Instituição")]
        public long InstituicaoID { get; set; }

        [Display(Name = "Instituição")]
        public string NomeInstituicao { get; set; } = string.Empty;
    }
}