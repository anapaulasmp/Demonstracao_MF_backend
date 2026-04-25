using Microsoft.EntityFrameworkCore;    
namespace Demonstracao_MF_backend.Models
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Aluno> Alunos { get; set; }// Representa a tabela "Alunos" no banco de dados
    }
}
