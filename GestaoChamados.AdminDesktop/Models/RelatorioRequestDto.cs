using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// Em GestaoChamados.AdminDesktop/Models/RelatorioRequestDto.cs
namespace GestaoChamados.AdminDesktop.Models
{
    internal class RelatorioRequestDto
    {
        public DateTime? DataInicio { get; set; }
        public DateTime? DataFim { get; set; }
    }
}
