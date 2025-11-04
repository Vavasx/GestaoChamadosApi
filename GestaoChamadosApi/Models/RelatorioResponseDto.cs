// Em GestaoChamadosApi/Models/RelatorioResponseDto.cs
namespace GestaoChamadosApi.Models
{
    public class RelatorioResponseDto
    {
        // Dados do Chamado
        public int IdChamado { get; set; }
        public string Descricao { get; set; }
        public string Status { get; set; }
        public string Prioridade { get; set; }
        public DateTime? DataAbertura { get; set; }
        public DateTime? DataFechamento { get; set; }

        // Dados do Solicitante (Quem abriu)
        public string SolicitanteNome { get; set; }

        // Dados da Categoria
        public string CategoriaNome { get; set; }

        // Dados do Técnico (Quem resolveu)
        public string TecnicoNome { get; set; } // Pode ser nulo se não foi resolvido
    }
}