namespace GestaoChamadosApi.Models // (Verifique seu namespace)
{
    public class UsuarioCreateDto
    {
        public string Nome { get; set; }
        public string Email { get; set; }
        public string Senha { get; set; }

        // O tipo deve ser "Colaborador" ou "Técnico"
        public string Tipo { get; set; }
        public string? Departamento { get; set; }
    }
}