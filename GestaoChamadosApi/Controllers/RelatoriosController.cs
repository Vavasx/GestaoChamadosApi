using GestaoChamadosApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization; // Para Segurança
using System.Security.Claims; // Para ler o Token

namespace GestaoChamadosApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Técnico")] // <-- SÓ TÉCNICOS (ADMINS) PODEM ACESSAR
    public class RelatoriosController : ControllerBase
    {
        private readonly ProjetoContext _context;

        public RelatoriosController(ProjetoContext context)
        {
            _context = context;
        }

        // Usamos POST para que possamos enviar o DTO (com as datas) no corpo
        [HttpPost("gerar")]
        public async Task<ActionResult<IEnumerable<RelatorioResponseDto>>> GerarRelatorio([FromBody] RelatorioRequestDto request)
        {
            // 1. Começa a consulta
            var query = _context.Chamados.AsQueryable();

            // 2. Aplica os filtros de data (se eles foram enviados)
            if (request.DataInicio.HasValue)
            {
                query = query.Where(c => c.DataAbertura >= request.DataInicio.Value);
            }
            if (request.DataFim.HasValue)
            {
                // Adicionamos 1 dia ao DataFim para incluir o dia inteiro (até 23:59:59)
                query = query.Where(c => c.DataAbertura <= request.DataFim.Value.AddDays(1));
            }

            // 3. Executa a consulta, fazendo os JOINs (Includes) e
            //    transformando o resultado no nosso DTO de Resposta (RelatorioResponseDto)
            var resultado = await query
                .Include(c => c.IdUsuarioNavigation) // JOIN com Usuario (Solicitante)
                .Include(c => c.IdCategoriaNavigation) // JOIN com Categoria
                .Include(c => c.Solucao) // JOIN com Solucao...
                    .ThenInclude(s => s.ResolvidoPorNavigation) // ...para pegar o Técnico
                .OrderByDescending(c => c.DataAbertura)
                .Select(c => new RelatorioResponseDto
                {
                    // Mapeia os dados
                    IdChamado = c.IdChamado,
                    Descricao = c.Descricao,
                    Status = c.Status,
                    Prioridade = c.Prioridade,
                    DataAbertura = c.DataAbertura,
                    DataFechamento = c.DataFechamento,

                    // Pega o nome do Solicitante (do IdUsuarioNavigation)
                    SolicitanteNome = c.IdUsuarioNavigation.Nome,

                    // Pega o nome da Categoria
                    CategoriaNome = c.IdCategoriaNavigation.NomeCategoria,

                    // Pega o nome do Técnico (SE existir uma solução)
                    // O '?' (operador nulo) previne erros se o chamado não tiver solução
                    TecnicoNome = c.Solucao.ResolvidoPorNavigation.Nome
                })
                .ToListAsync();

            return Ok(resultado);
        }
    }
}