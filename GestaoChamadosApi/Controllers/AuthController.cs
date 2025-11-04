using GestaoChamadosApi.Models; // (Seu namespace está "GestaoChamadosApi")
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;
using System.IdentityModel.Tokens.Jwt; // <-- Adicionado para JWT
using System.Security.Claims; // <-- Adicionado para JWT
using Microsoft.IdentityModel.Tokens; // <-- Adicionado para JWT

namespace GestaoChamadosApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
       

        private readonly ProjetoContext _context;
        private readonly IConfiguration _configuration;

        // 1. Construtor ATUALIZADO para receber OS DOIS
        public AuthController(ProjetoContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration; 
        }

    

        // 2. Endpoint de Login
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto loginRequest)
        {
            // 3. Busca o usuário pelo e-mail
            var usuario = await _context.Usuarios
                                  .FirstOrDefaultAsync(u => u.Email == loginRequest.Email);

            // 4. Se o usuário não existe
            if (usuario == null)
            {
                return Unauthorized(new { message = "Email ou senha inválidos" });
            }

            // 5. Verificação da Senha com HASH
            using (var sha512 = SHA512.Create())
            {
                var senhaBytes = Encoding.UTF8.GetBytes(loginRequest.Senha);
                var senhaHash = sha512.ComputeHash(senhaBytes);

                // 6. Compara o hash
                if (!usuario.Senha.SequenceEqual(senhaHash))
                {
                    return Unauthorized(new { message = "Email ou senha inválidos" });
                }
            }

            // 7. Se chegou aqui, o login está CORRETO!
            // Bloco de Geração do Token JWT (como no Passo 4.5.4)

            // Lê a chave secreta do appsettings.json
            var jwtKey = _configuration["Jwt:Key"];
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            // Cria os "Claims" (informações dentro do token)
            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, usuario.IdUsuario.ToString()), // ID do usuário
                new Claim(JwtRegisteredClaimNames.Email, usuario.Email),
                new Claim(ClaimTypes.Role, usuario.Tipo), // "Colaborador" ou "Técnico"
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()) // Um ID único para o token
            };

            // Define as configurações do token
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddHours(8), // Token expira em 8 horas
                Issuer = _configuration["Jwt:Issuer"],
                Audience = _configuration["Jwt:Audience"],
                SigningCredentials = credentials
            };

            // Cria e escreve o token
            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);
            var tokenString = tokenHandler.WriteToken(token);

            // 8. Retorna o token e os dados do usuário
            return Ok(new
            {
                message = "Login bem-sucedido!",
                token = tokenString, // <-- O TOKEN!
                usuario = new { usuario.IdUsuario, usuario.Nome, usuario.Email, usuario.Tipo }
            });
        }
    }
}