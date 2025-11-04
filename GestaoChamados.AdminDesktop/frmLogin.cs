using GestaoChamados.AdminDesktop.Models;
using Newtonsoft.Json;
using System.Net.Http;
using System.Text;

namespace GestaoChamados.AdminDesktop
{
    public partial class frmLogin : Form
    {
        // <-- MUDANÇA 1: Adicionamos esta linha para salvar o token
        // Variável estática para guardar o token após o login
        public static string JwtToken { get; private set; }

        public frmLogin()
        {
            InitializeComponent();
        }

        private async void btnEntrar_Click(object sender, EventArgs e)
        {
            // 1. VERIFIQUE A URL DA SUA API (localhost:????)
            // Vá no launchSettings.json da sua API para pegar a porta HTTPS correta.
            string apiUrl = "https://localhost:7200/api/auth/login"; // <-- ATUALIZE ESTA PORTA

            // 2. Cria o objeto HttpClient
            using (var httpClient = new HttpClient())
            {
                // 3. Cria o objeto de Request (DTO)
                var loginRequest = new LoginRequestDto
                {
                    Email = txtEmail.Text,
                    Senha = txtSenha.Text
                };

                // 4. Serializa (transforma) o objeto C# em uma string JSON
                var jsonRequest = JsonConvert.SerializeObject(loginRequest);
                var content = new StringContent(jsonRequest, Encoding.UTF8, "application/json");

                try
                {
                    // 5. Envia o POST para a API
                    var response = await httpClient.PostAsync(apiUrl, content);

                    // 6. Lê a resposta (como string)
                    var jsonResponse = await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode)
                    {
                        // SUCESSO (Código 200-299)
                        var loginResponse = JsonConvert.DeserializeObject<LoginResponseDto>(jsonResponse);

                        // 7. VERIFICA SE É UM TÉCNICO (ADMIN)
                        if (loginResponse.Usuario.Tipo != "Técnico")
                        {
                            MessageBox.Show("Acesso negado. Este aplicativo é restrito a Técnicos.", "Erro de Permissão", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        // <-- MUDANÇA 2: Atualizamos o bloco de SUCESSO
                        // 8. SUCESSO!
                        // Salva o token globalmente
                        JwtToken = loginResponse.Token;

                        MessageBox.Show($"Bem-vindo, {loginResponse.Usuario.Nome}!", "Login bem-sucedido", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Abre a tela de Cadastro de Usuário
                        frmCadastroUsuario frmCadastro = new frmCadastroUsuario();
                        frmCadastro.Show(); // Mostra a nova tela

                        this.Hide(); // Esconde a tela de login
                    }
                    else
                    {
                        // FALHA (Código 401, 404, 500, etc.)
                        var errorResponse = JsonConvert.DeserializeObject<dynamic>(jsonResponse);
                        MessageBox.Show(errorResponse.message.ToString(), "Erro de Login", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    // Falha de conexão (API desligada, etc)
                    MessageBox.Show($"Não foi possível conectar à API. Verifique se ela está rodando.\nErro: {ex.Message}", "Erro de Conexão", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }

}