using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace GestaoChamados.AdminDesktop.Models
{
    internal class LoginResponseDto
    {
        public string Message { get; set; }
        public string Token { get; set; }
        public UsuarioDto Usuario { get; set; }
    }

    internal class UsuarioDto
    {
        public int IdUsuario { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
        public string Tipo { get; set; } // "Colaborador" ou "Técnico"
    }
}