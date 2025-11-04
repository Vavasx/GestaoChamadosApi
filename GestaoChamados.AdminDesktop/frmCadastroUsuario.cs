using GestaoChamados.AdminDesktop.Models;
using Newtonsoft.Json;
using System.Net.Http;
using System.Net.Http.Headers; // <-- IMPORTANTE para o Token
using System.Text;
// (Note que eu limpei os 'usings' desnecessários que você tinha)

namespace GestaoChamados.AdminDesktop
{
    public partial class frmCadastroUsuario : Form
    {
        public frmCadastroUsuario()
        {
            InitializeComponent();
        }

        // 1. MÉTODO RENOMEADO para corresponder ao Passo 1
        private async void btnCadastrar(object sender, EventArgs e)
        {
            // 2. URL do endpoint (ATUALIZAR A PORTA se for diferente)
            string apiUrl = "https://localhost:7200/api/Usuarios"; // 

            // 3. Validação (NOMES DOS CONTROLES CORRIGIDOS)
            if (string.IsNullOrWhiteSpace(textBox1.Text) || // era txtNome
                string.IsNullOrWhiteSpace(maskedTextBox2.Text) || // era txtEmailCadastro
                string.IsNullOrWhiteSpace(maskedTextBox1.Text) || // era txtSenhaCadastro
                comboBox1.SelectedItem == null) // era cmbTipo
            {
                MessageBox.Show("Por favor, preencha todos os campos obrigatórios (Nome, Email, Senha, Tipo).", "Campos Vazios", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 4. Cria o DTO (NOMES DOS CONTROLES CORRIGIDOS)
            var novoUsuario = new UsuarioCreateDto
            {
                Nome = textBox1.Text,
                Email = maskedTextBox2.Text,
                Senha = maskedTextBox1.Text,
                Tipo = comboBox1.SelectedItem.ToString(),
                Departamento = maskedTextBox3.Text // era txtDepartamento
            };

            // 5. Cria o HttpClient
            using (var httpClient = new HttpClient())
            {
                try
                {
                    // 6. ETAPA CRUCIAL: Adicionar o Token JWT ao Header
                    string token = frmLogin.JwtToken;
                    httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                    // 7. Serializa o novo usuário para JSON
                    var jsonRequest = JsonConvert.SerializeObject(novoUsuario);
                    var content = new StringContent(jsonRequest, Encoding.UTF8, "application/json");

                    // 8. Envia o POST para a API
                    var response = await httpClient.PostAsync(apiUrl, content);

                    // 9. Lê a resposta
                    var jsonResponse = await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode)
                    {
                        // SUCESSO (Código 201 Created)
                        MessageBox.Show("Usuário cadastrado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Limpa os campos (NOMES DOS CONTROLES CORRIGIDOS)
                        textBox1.Clear();
                        maskedTextBox2.Clear();
                        maskedTextBox1.Clear();
                        maskedTextBox3.Clear();
                        comboBox1.SelectedIndex = -1;
                    }
                    else
                    {
                        // FALHA
                        var errorResponse = JsonConvert.DeserializeObject<dynamic>(jsonResponse);
                        MessageBox.Show(errorResponse.message.ToString(), "Erro ao Cadastrar", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    // Falha de conexão
                    MessageBox.Show($"Não foi possível conectar à API. Verifique se ela está rodando.\nErro: {ex.Message}", "Erro de Conexão", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            frmRelatorios frmRel = new frmRelatorios();
            frmRel.Show(); // Abre a tela de relatórios
        }

        // TODOS AQUELES MÉTODOS DE EVENTO FANTASMAS FORAM REMOVIDOS
    }
}