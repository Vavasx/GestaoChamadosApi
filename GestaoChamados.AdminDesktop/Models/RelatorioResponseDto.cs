using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestaoChamados.AdminDesktop.Models
{
    internal class RelatorioResponseDto
    {
        // Dados do Chamado
        public int IdChamado { get; set; }
        public string Descricao { get; set; }
        public string Status { get; set; }
        public string Prioridade { get; set; }
        public DateTime DataAbertura { get; set; }
        public DateTime? DataFechamento { get; set; }

        // Dados "JOIN" que a API envia
        public string SolicitanteNome { get; set; }
        public string CategoriaNome { get; set; }
        public string TecnicoNome { get; set; }
    }
}