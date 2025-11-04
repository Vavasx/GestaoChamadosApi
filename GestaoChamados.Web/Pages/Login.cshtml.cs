using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Net.Http;
using System.Text;
using Newtonsoft.Json;

// --- USINGS ADICIONADOS PARA AUTENTICAÇÃO ---
using System.Security.Claims; // Para os "Claims" (informações do usuário)
using Microsoft.AspNetCore.Authentication.Cookies; // Para o "Esquema" de Cookies
using Microsoft.AspNetCore.Authentication; // Para o HttpContext.SignInAsync
using System.IdentityModel.Tokens.Jwt; // Para ler o Token JWT

namespace GestaoChamados.Web.Pages
{
    public class LoginModel : PageModel
    {
        [BindProperty]
        public InputModel Input { get; set; }

        public string ReturnUrl { get; set; }

        public class InputModel
        {
            [Required(ErrorMessage = "O campo Email é obrigatório.")]
            [EmailAddress(ErrorMessage = "O Email não é um endereço válido.")]
            public string Email { get; set; }

            [Required(ErrorMessage = "O campo Senha é obrigatório.")]
            [DataType(DataType.Password)]
            public string Senha { get; set; }
        }

        // --- Modelos (DTOs) para conversar com a API ---
        // (Estes foram ATUALIZADOS para corresponder 100% à resposta da API)
        private class LoginRequestDto
        {
            public string Email { get; set; }
            public string Senha { get; set; }
        }

        private class LoginResponseDto
        {
            public string Message { get; set; }
            public string Token { get; set; }
            public UsuarioDto Usuario { get; set; }
        }

        private class UsuarioDto
        {
            public int IdUsuario { get; set; }
            public string Nome { get; set; }
            public string Email { get; set; }
            public string Tipo { get; set; } // "Colaborador" ou "Técnico"
        }

        // --- Lógica da Página ---

        public void OnGet()
        {
            // Apenas carrega a página
        }

        public async Task<IActionResult> OnPostAsync()
        {
            ReturnUrl = Url.Content("~/");

            if (!ModelState.IsValid)
            {
                return Page();
            }

            using (var httpClient = new HttpClient())
            {
                // ATUALIZE A PORTA para a porta da sua API (ex: 7200)
                string apiUrl = "https://localhost:7200/api/auth/login";

                var loginRequest = new LoginRequestDto
                {
                    Email = Input.Email,
                    Senha = Input.Senha
                };

                var jsonRequest = JsonConvert.SerializeObject(loginRequest);
                var content = new StringContent(jsonRequest, Encoding.UTF8, "application/json");

                try
                {
                    var response = await httpClient.PostAsync(apiUrl, content);
                    var jsonResponse = await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode)
                    {
                        // SUCESSO! A API retornou o token
                        var loginResponse = JsonConvert.DeserializeObject<LoginResponseDto>(jsonResponse);

                        // --- INÍCIO DA NOVA LÓGICA DE COOKIE ---

                        // 3. LER O TOKEN e Criar os Claims para o Cookie
                        var tokenHandler = new JwtSecurityTokenHandler();
                        var jwtToken = tokenHandler.ReadJwtToken(loginResponse.Token);

                        // Pegamos os "Claims" (informações) de dentro do token
                        // (A API colocou Sub=ID, Email=Email, Role=Tipo)
                        var claims = jwtToken.Claims.ToList();

                        // Adicionamos o próprio token como um "claim"
                        // Isso é útil se precisarmos fazer futuras chamadas à API
                        claims.Add(new Claim("access_token", loginResponse.Token));

                        // 4. CRIAR A IDENTIDADE DO USUÁRIO
                        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                        var authProperties = new AuthenticationProperties
                        {
                            IsPersistent = true, // "Lembrar-me" (cookie persistente)
                            ExpiresUtc = jwtToken.ValidTo // Faz o cookie expirar junto com o Token JWT
                        };

                        // 5. CRIA O COOKIE e "Loga" o usuário no *site*
                        await HttpContext.SignInAsync(
                            CookieAuthenticationDefaults.AuthenticationScheme,
                            new ClaimsPrincipal(identity),
                            authProperties);

                        // --- FIM DA NOVA LÓGICA DE COOKIE ---

                        // 6. Redireciona para a página principal
                        return LocalRedirect(ReturnUrl);
                    }
                    else
                    {
                        // FALHA (Ex: 401 - Email/Senha inválidos)
                        var errorResponse = JsonConvert.DeserializeObject<dynamic>(jsonResponse);
                        ModelState.AddModelError(string.Empty, errorResponse.message.ToString());
                        return Page();
                    }
                }
                catch (Exception ex)
                {
                    // Falha de conexão (API desligada)
                    ModelState.AddModelError(string.Empty, $"Não foi possível conectar à API. {ex.Message}");
                    return Page();
                }
            }
        }
    }
}