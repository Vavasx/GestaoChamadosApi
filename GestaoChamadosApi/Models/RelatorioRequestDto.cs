// Em GestaoChamadosApi/Models/RelatorioRequestDto.cs
namespace GestaoChamadosApi.Models
{
    public class RelatorioRequestDto
    {
        // O [?] significa que elas podem ser nulas (opcionais)
        public DateTime? DataInicio { get; set; }
        public DateTime? DataFim { get; set; }
    }
}