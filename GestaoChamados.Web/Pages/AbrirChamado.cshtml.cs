using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Net.Http;
using System.Net.Http.Headers; // Para AuthenticationHeaderValue
using System.Security.Claims; // Para ler o Token do Cookie
using System.Text;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Mvc.Rendering; // Para o SelectList
using Microsoft.AspNetCore.Authorization; // Para [Authorize]

namespace GestaoChamados.Web.Pages

{
    [Authorize] // <-- Protege a página
    public class AbrirChamadoModel : PageModel
    {
        // --- Propriedades para o Formulário ---

        [BindProperty]
        public InputModel Input { get; set; }

        // Propriedade para popular o Dropdown
        public SelectList CategoriasDisponiveis { get; set; }

        // --- Modelos (DTOs) ---

        public class InputModel
        {
            [Required(ErrorMessage = "A Categoria é obrigatória.")]
            public int IdCategoria { get; set; }

            [Required(ErrorMessage = "A Descrição é obrigatória.")]
            [StringLength(1000, MinimumLength = 10, ErrorMessage = "A descrição deve ter entre 10 e 1000 caracteres.")]
            public string Descricao { get; set; }
        }

        // DTO para receber as categorias da API
        private class CategoriaDto
        {
            public int IdCategoria { get; set; }
            public string NomeCategoria { get; set; }
        }

        // DTO para enviar o chamado para a API
        private class ChamadoCreateDto
        {
            public int IdCategoria { get; set; }
            public string Descricao { get; set; }
        }

        // URL da API 
        private const string ApiUrlBase = "https://localhost:7200/api"; 

        // --- Lógica da Página ---

        // Método OnGetAsync: Executado ao CARREGAR a página
        public async Task<IActionResult> OnGetAsync()
        {
            // Carrega as categorias para o dropdown
            await LoadCategoriasAsync();
            return Page();
        }

        // Método OnPostAsync: Executado ao ENVIAR o formulário
        public async Task<IActionResult> OnPostAsync()
        {
            // 1. Se o formulário tiver erros (ex: descrição vazia), recarrega a página
            if (!ModelState.IsValid)
            {
                await LoadCategoriasAsync(); // Recarrega o dropdown
                return Page();
            }

            // 2. Pegar o Token JWT que salvamos no Cookie de Login
            string token = User.FindFirstValue("access_token");

            if (string.IsNullOrEmpty(token))
            {
                // Se não achar o token, manda o usuário logar de novo
                return RedirectToPage("/Login");
            }

            // 3. Montar o DTO para enviar à API
            var novoChamado = new ChamadoCreateDto
            {
                IdCategoria = Input.IdCategoria,
                Descricao = Input.Descricao
            };

            // 4. Enviar para a API
            using (var httpClient = new HttpClient())
            {
                // Adiciona o token "Bearer" no cabeçalho
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                var jsonRequest = JsonConvert.SerializeObject(novoChamado);
                var content = new StringContent(jsonRequest, Encoding.UTF8, "application/json");

                try
                {
                    var response = await httpClient.PostAsync($"{ApiUrlBase}/Chamados", content);

                    if (response.IsSuccessStatusCode)
                    {
                        // SUCESSO! Redireciona para a Home (ou para uma pág "Meus Chamados")
                        // TODO: Adicionar uma TempData "Mensagem de Sucesso"
                        return RedirectToPage("/Index");
                    }
                    else
                    {
                        // FALHA (API retornou 400, 401, etc)
                        var jsonResponse = await response.Content.ReadAsStringAsync();
                        var errorResponse = JsonConvert.DeserializeObject<dynamic>(jsonResponse);
                        ModelState.AddModelError(string.Empty, $"Erro da API: {errorResponse.message}");
                        await LoadCategoriasAsync(); // Recarrega o dropdown
                        return Page();
                    }
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, $"Não foi possível conectar à API. {ex.Message}");
                    await LoadCategoriasAsync(); // Recarrega o dropdown
                    return Page();
                }
            }
        }

        // Função de apoio para carregar o Dropdown de Categorias
        private async Task LoadCategoriasAsync()
        {
            using (var httpClient = new HttpClient())
            {
                try
                {
                    // Chama o novo endpoint que criamos
                    var response = await httpClient.GetAsync($"{ApiUrlBase}/Categorias");
                    if (response.IsSuccessStatusCode)
                    {
                        var jsonResponse = await response.Content.ReadAsStringAsync();
                        var categorias = JsonConvert.DeserializeObject<List<CategoriaDto>>(jsonResponse);

                        // Converte a lista de DTOs em um SelectList para o HTML
                        CategoriasDisponiveis = new SelectList(categorias, "IdCategoria", "NomeCategoria");
                    }
                    else
                    {
                        // Se falhar, o dropdown ficará vazio
                        CategoriasDisponiveis = new SelectList(new List<CategoriaDto>(), "IdCategoria", "NomeCategoria");
                    }
                }
                catch
                {
                    // Se a API estiver offline, o dropdown ficará vazio
                    CategoriasDisponiveis = new SelectList(new List<CategoriaDto>(), "IdCategoria", "NomeCategoria");
                }
            }
        }
    }
}