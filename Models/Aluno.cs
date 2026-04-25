using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Demonstracao_MF_backend.Models
{
    [Table("Alunos")] // Especifica o nome da tabela no banco de dados
    public class Aluno
    {
      
        [Key]// Especifica que a propriedade Id é a chave primária
        public int Id { get; set; }

        [Required(ErrorMessage = "Obrigatório informar o nome")]
        public string Nome { get; set; }

        [Required(ErrorMessage = "Obrigatório informar o email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Obrigatório informar o telefone")]
        public string Telefone { get; set; }

        [Required(ErrorMessage = "Obrigatório informar a matrícula")]
        public string Matrícula { get; set; }

        [Required(ErrorMessage = "Obrigatório informar a data de nascimento")]
        public DateTime DataNascimento { get; set; }
    }
}
