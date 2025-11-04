using GestaoChamadosApi.Models; // <-- ESTA É A LINHA QUE FALTAVA
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestaoChamadosApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriasController : ControllerBase
    {
        private readonly ProjetoContext _context;

        public CategoriasController(ProjetoContext context)
        {
            _context = context;
        }

        // GET: api/Categorias
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Categoria>>> GetCategorias()
        {
            // Simplesmente retorna todas as categorias do banco
            return await _context.Categorias.ToListAsync();
        }
    }
}