// Em GestaoChamados.AdminDesktop/Models/UsuarioCreateDto.cs
namespace GestaoChamados.AdminDesktop.Models
{
    internal class UsuarioCreateDto
    {
        public string Nome { get; set; }
        public string Email { get; set; }
        public string Senha { get; set; }
        public string Tipo { get; set; } // "Colaborador" ou "Técnico"
        public string Departamento { get; set; }
    }
}