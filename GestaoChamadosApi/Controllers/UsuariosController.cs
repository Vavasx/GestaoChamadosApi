using GestaoChamadosApi.Models; // (Verifique seu namespace)
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authorization; // <-- IMPORTANTE para segurança

namespace GestaoChamadosApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // <-- 1. "PORTÃO" PRINCIPAL: Ninguém entra neste controller sem um token JWT válido.
    public class UsuariosController : ControllerBase
    {
        private readonly ProjetoContext _context;

        public UsuariosController(ProjetoContext context)
        {
            _context = context;
        }

        // POST: api/Usuarios
        [HttpPost]
        // <-- 2. "SEGURANÇA VIP": Mesmo com token, só entra aqui se o token tiver a Role="Técnico"
        [Authorize(Roles = "Técnico")]
        public async Task<IActionResult> CreateUsuario([FromBody] UsuarioCreateDto request)
        {
            // 3. Verifica se o e-mail já existe
            if (await _context.Usuarios.AnyAsync(u => u.Email == request.Email))
            {
                return BadRequest(new { message = "O e-mail informado já está em uso." });
            }

            // 4. Criptografa a senha do novo usuário (MESMO MÉTODO do AuthController)
            byte[] senhaHash;
            using (var sha512 = SHA512.Create())
            {
                var senhaBytes = Encoding.UTF8.GetBytes(request.Senha);
                senhaHash = sha512.ComputeHash(senhaBytes);
            }

            // 5. Cria a nova entidade Usuario
            var novoUsuario = new Usuario
            {
                Nome = request.Nome,
                Email = request.Email,
                Senha = senhaHash, // Salva a senha criptografada
                Tipo = request.Tipo, // "Colaborador" ou "Técnico"
                Departamento = request.Departamento,
                DataCadastro = DateTime.UtcNow // Data de agora
            };

            // 6. Salva no banco de dados
            _context.Usuarios.Add(novoUsuario);
            await _context.SaveChangesAsync();

            // 7. Retorna o status 201 Created (Sucesso)
            // (Não retornamos a senha/hash por segurança)
            return CreatedAtAction(nameof(GetUsuario), new { id = novoUsuario.IdUsuario }, new
            {
                message = "Usuário criado com sucesso!",
                usuario = new { novoUsuario.IdUsuario, novoUsuario.Nome, novoUsuario.Email, novoUsuario.Tipo }
            });
        }

        // GET: api/Usuarios/5
        // (Este método é apenas de apoio para o CreatedAtAction funcionar)
        [HttpGet("{id}")]
        [Authorize(Roles = "Técnico")] // Também protegido
        public async Task<IActionResult> GetUsuario(int id)
        {
            var usuario = await _context.Usuarios
                .Select(u => new { u.IdUsuario, u.Nome, u.Email, u.Tipo, u.Departamento })
                .FirstOrDefaultAsync(u => u.IdUsuario == id);

            if (usuario == null)
            {
                return NotFound();
            }
            return Ok(usuario);
        }
    }
}