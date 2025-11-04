using System;
using System.Collections.Generic;

namespace GestaoChamadosApi.Models;

public partial class Chamado
{
    public int IdChamado { get; set; }

    public int IdUsuario { get; set; }

    public int IdCategoria { get; set; }

    public string Descricao { get; set; } = null!;

    public string? Status { get; set; }

    public string? Prioridade { get; set; }

    public DateTime? DataAbertura { get; set; }

    public DateTime? DataFechamento { get; set; }

    public virtual ICollection<HistoricoChamado> HistoricoChamados { get; set; } = new List<HistoricoChamado>();

    public virtual Categoria IdCategoriaNavigation { get; set; } = null!;

    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;

    public virtual Solucao? Solucao { get; set; }
}
