using System;
using System.Collections.Generic;

namespace GestaoChamadosApi.Models;

public partial class Solucao
{
    public int IdSolucao { get; set; }

    public int IdChamado { get; set; }

    public string Descricao { get; set; } = null!;

    public int? ResolvidoPor { get; set; }

    public DateTime? DataResolucao { get; set; }

    public virtual Chamado IdChamadoNavigation { get; set; } = null!;

    public virtual Usuario? ResolvidoPorNavigation { get; set; }
}
