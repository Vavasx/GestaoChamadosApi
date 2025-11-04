using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims; // Para ler o token
using System.Net.Http;
using System.Net.Http.Headers; // Para o Header de Autenticação
using Newtonsoft.Json;
using Microsoft.AspNetCore.Authorization;

namespace GestaoChamados.Web.Pages
{
    [Authorize] // Protege a página
    public class MeusChamadosModel : PageModel
    {
        // --- Propriedade para a View (HTML) ---
        // Vamos guardar a lista de chamados aqui
        public List<ChamadoDto> Chamados { get; set; } = new List<ChamadoDto>();

        // --- Modelos (DTOs) para receber os dados da API ---
        // (Estes DTOs devem espelhar a resposta da sua API)
        public class ChamadoDto
        {
            public int IdChamado { get; set; }
            public string Descricao { get; set; }
            public string Status { get; set; }
            public DateTime DataAbertura { get; set; }
            public DateTime? DataFechamento { get; set; }
            public CategoriaDto IdCategoriaNavigation { get; set; } // O objeto Categoria
        }

        public class CategoriaDto
        {
            public string NomeCategoria { get; set; }
        }

        // URL da API (ATUALIZE A PORTA
        private const string ApiUrlBase = "https://localhost:7200/api"; 

        // --- Lógica da Página ---

        // Método OnGetAsync: Executado ao CARREGAR a página
        public async Task OnGetAsync()
        {
            // 1. Pegar o Token JWT que salvamos no Cookie de Login
            string token = User.FindFirstValue("access_token");

            if (string.IsNullOrEmpty(token))
            {
                // (Isso não deve acontecer por causa do [Authorize], mas é uma boa prática)
                Chamados = new List<ChamadoDto>(); // Garante que a lista esteja vazia
                return;
            }

            // 2. Criar o HttpClient e adicionar o Token
            using (var httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                try
                {
                    // 3. Chamar o novo endpoint da API
                    var response = await httpClient.GetAsync($"{ApiUrlBase}/Chamados/meus-chamados");

                    if (response.IsSuccessStatusCode)
                    {
                        // SUCESSO!
                        var jsonResponse = await response.Content.ReadAsStringAsync();
                        // Desserializa a resposta JSON em nossa lista de DTOs
                        Chamados = JsonConvert.DeserializeObject<List<ChamadoDto>>(jsonResponse);
                    }
                    else
                    {
                        // Se a API falhar, apenas mostramos uma lista vazia
                        Chamados = new List<ChamadoDto>();
                        // TODO: Mostrar uma mensagem de erro na tela
                    }
                }
                catch (Exception ex)
                {
                    // Se a API estiver offline, mostramos uma lista vazia
                    Chamados = new List<ChamadoDto>();
                    // TODO: Registrar o erro (ex.Message)
                }
            }
        }
    }
}