using System;
using System.Collections.Generic;

namespace GestaoChamadosApi.Models;

public partial class HistoricoChamado
{
    public int IdHistorico { get; set; }

    public int IdChamado { get; set; }

    public string StatusAnterior { get; set; } = null!;

    public string StatusNovo { get; set; } = null!;

    public int ModificadoPor { get; set; }

    public DateTime? DataModificacao { get; set; }

    public virtual Chamado IdChamadoNavigation { get; set; } = null!;

    public virtual Usuario ModificadoPorNavigation { get; set; } = null!;
}
