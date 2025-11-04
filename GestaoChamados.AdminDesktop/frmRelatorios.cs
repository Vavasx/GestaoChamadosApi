using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using GestaoChamados.AdminDesktop.Models;
using Newtonsoft.Json;
using System.Net.Http;
using System.Net.Http.Headers; // Para o Token

namespace GestaoChamados.AdminDesktop
{
    public partial class frmRelatorios : Form
    {
        public frmRelatorios()
        {
            InitializeComponent();
        }

        private async void btnGerarRelatorio_Click(object sender, EventArgs e)
        {
            // 1. URL do endpoint de relatório (ATUALIZE A PORTA se for diferente)
            string apiUrl = "https://localhost:7200/api/Relatorios/gerar"; // <-- ATUALIZE ESTA PORTA

            // 2. Cria o objeto de Request (DTO) com as datas da tela
            var requestFiltro = new RelatorioRequestDto
            {
                // O DateTimePicker sempre tem um valor, então usamos .Value
                DataInicio = dtpDataInicio.Value,
                DataFim = dtpDataFim.Value
            };

            // 3. Cria o HttpClient
            using (var httpClient = new HttpClient())
            {
                try
                {
                    // 4. ETAPA CRUCIAL: Adicionar o Token JWT do "Técnico"
                    // Pegamos o token que salvamos estaticamente no frmLogin
                    string token = frmLogin.JwtToken;
                    httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                    // 5. Serializa o filtro de data para JSON
                    var jsonRequest = JsonConvert.SerializeObject(requestFiltro);
                    var content = new StringContent(jsonRequest, Encoding.UTF8, "application/json");

                    // 6. Envia o POST para a API
                    var response = await httpClient.PostAsync(apiUrl, content);

                    // 7. Lê a resposta
                    var jsonResponse = await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode)
                    {
                        // SUCESSO (Código 200 OK)
                        // Desserializa a resposta JSON na lista de DTOs
                        var relatorio = JsonConvert.DeserializeObject<List<RelatorioResponseDto>>(jsonResponse);

                        // 8. A "Mágica" do DataGridView:
                        // Apenas diga a ele que a Fonte de Dados é a sua lista
                        dgvRelatorio.DataSource = relatorio;
                    }
                    else
                    {
                        // FALHA (API retornou 401, 403, 500, etc.)
                        var errorResponse = JsonConvert.DeserializeObject<dynamic>(jsonResponse);
                        MessageBox.Show(errorResponse.message?.ToString() ?? "Erro ao gerar relatório.", "Erro da API", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    // Falha de conexão (API desligada, etc)
                    MessageBox.Show($"Não foi possível conectar à API. Verifique se ela está rodando.\nErro: {ex.Message}", "Erro de Conexão", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
