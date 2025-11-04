using System;
using System.Collections.Generic;

namespace GestaoChamadosApi.Models;

public partial class Categoria
{
    public int IdCategoria { get; set; }

    public string NomeCategoria { get; set; } = null!;

    public string? Descricao { get; set; }

    public virtual ICollection<Chamado> Chamados { get; set; } = new List<Chamado>();
}
