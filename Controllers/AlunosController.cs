using Demonstracao_MF_backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Demonstracao_MF_backend.Controllers
{
    public class AlunosController : Controller
    {
        private readonly AppDbContext _context; // Declaração do campo para o contexto do banco de dados    
        public AlunosController(AppDbContext context ) // Construtor vazio, sem dependências 
        {
            _context = context; // Inicialização do campo do contexto do banco de dados
        }
        public async Task<IActionResult> Index()
        {
            var alunos = await _context.Alunos.ToListAsync(); // Recupera a lista de alunos do banco de dados
            return View(alunos); // Retorna a view com a lista de alunos
        }

        public IActionResult Criar()
        {
            return View(); // Retorna a view para criar um novo aluno
        }

        [HttpPost]
        public async Task <IActionResult> Criar(Aluno aluno)
        {
            if (ModelState.IsValid) // Verifica se o modelo é válido
            {
                _context.Alunos.Add(aluno); // Adiciona o novo aluno ao contexto do banco de dados
                _context.SaveChanges(); // Salva as alterações no banco de dados
                return RedirectToAction(nameof(Index)); // Redireciona para a ação Index após criar o aluno
            }
            return View(); // Retorna a view para criar um novo aluno
        }
    }
}
