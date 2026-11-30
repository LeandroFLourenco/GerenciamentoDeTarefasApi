namespace GerenciamentoDeTarefasApi.DTO
{
    public class TarefaDTO
    {
        public string Titulo { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public DateTime DataDeCriacao { get; set; }
        public DateTime? DataDeConclusao { get; set; }
    }
}
