using System;
using System.Collections.Generic;

namespace GestaoChamadosApi.Models;

public partial class Usuario
{
    public int IdUsuario { get; set; }

    public string Nome { get; set; } = null!;

    public string Email { get; set; } = null!;

    public byte[] Senha { get; set; } = null!;

    public string Tipo { get; set; } = null!;

    public string? Departamento { get; set; }

    public DateTime? DataCadastro { get; set; }

    public virtual ICollection<Chamado> Chamados { get; set; } = new List<Chamado>();

    public virtual ICollection<HistoricoChamado> HistoricoChamados { get; set; } = new List<HistoricoChamado>();

    public virtual ICollection<Solucao> Solucaos { get; set; } = new List<Solucao>();
}
