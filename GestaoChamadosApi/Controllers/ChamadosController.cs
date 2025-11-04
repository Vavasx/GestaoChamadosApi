using GestaoChamadosApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization; // <-- Importante
using System.Security.Claims; // <-- Importante para ler o Token

namespace GestaoChamadosApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // <-- 1. "PORTÃO" PRINCIPAL: Só usuários logados (qualquer role)
    public class ChamadosController : ControllerBase
    {
        private readonly ProjetoContext _context;

        public ChamadosController(ProjetoContext context)
        {
            _context = context;
        }

        // POST: api/Chamados
        [HttpPost]
        public async Task<IActionResult> CreateChamado([FromBody] ChamadoCreateDto request)
        {
            // 2. PEGAR O ID DO USUÁRIO LOGADO (de dentro do Token JWT)
            // Esta é a forma mais segura de saber quem está abrindo o chamado.
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdString))
            {
                return Unauthorized(new { message = "Token inválido ou não contém ID do usuário." });
            }

            if (!int.TryParse(userIdString, out int idUsuario))
            {
                return Unauthorized(new { message = "ID do usuário no token não é um número válido." });
            }

            // 3. Verifica se a categoria enviada existe
            var categoriaExiste = await _context.Categorias.AnyAsync(c => c.IdCategoria == request.IdCategoria);
            if (!categoriaExiste)
            {
                return BadRequest(new { message = "Categoria inválida." });
            }

            // 4. Cria a nova entidade Chamado
            var novoChamado = new Chamado
            {
                IdUsuario = idUsuario, // <-- ID pego do Token
                IdCategoria = request.IdCategoria,
                Descricao = request.Descricao,

                // Valores padrão definidos no seu banco
                Status = "Aberto",
                Prioridade = "Média",
                DataAbertura = DateTime.UtcNow // Data de agora
            };

            // 5. Salva no banco de dados
            _context.Chamados.Add(novoChamado);
            await _context.SaveChangesAsync();

            // 6. Retorna o status 201 Created (Sucesso)
            return CreatedAtAction(nameof(GetChamado), new { id = novoChamado.IdChamado }, novoChamado);
        }

        // GET: api/Chamados/5
        // (Este método é apenas de apoio para o CreatedAtAction)
        [HttpGet("{id}")]
        public async Task<IActionResult> GetChamado(int id)
        {
            var chamado = await _context.Chamados.FindAsync(id);

            if (chamado == null)
            {
                return NotFound();
            }

            // Apenas o usuário que criou ou um técnico podem ver
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userRole = User.FindFirstValue(ClaimTypes.Role);

            if (chamado.IdUsuario.ToString() != userIdString && userRole != "Técnico")
            {
                return Forbid(); // 403 Proibido
            }

            return Ok(chamado);
        }
        // GET: api/Chamados/meus-chamados
        [HttpGet("meus-chamados")]
        public async Task<ActionResult<IEnumerable<Chamado>>> GetMeusChamados()
        {
            // 1. Pegar o ID do usuário logado (exatamente como fizemos no POST)
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // (Validação extra, embora o [Authorize] já nos proteja)
            if (!int.TryParse(userIdString, out int idUsuario))
            {
                return Unauthorized(new { message = "ID do usuário no token não é um número válido." });
            }

            // 2. Buscar no banco TODOS os chamados ONDE o IdUsuario é o do token
            var chamados = await _context.Chamados
                .Where(c => c.IdUsuario == idUsuario)
                .Include(c => c.IdCategoriaNavigation) // <-- IMPORTANTE: Isso "inclui" os dados da Categoria
                .OrderByDescending(c => c.DataAbertura) // Mais recentes primeiro
                .ToListAsync();

            // 3. Retorna a lista (pode ser uma lista vazia, se ele não tiver chamados)
            return Ok(chamados);
        }
    }
}