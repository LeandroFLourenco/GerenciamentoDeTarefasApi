using GerenciamentoDeTarefasApi.Domain;
namespace GerenciamentoDeTarefasApi.Interface
{
    public interface ITarefaRepository
    {
        void Inserir(Tarefa tarefa);
        Tarefa BuscarPorId(int id);
        List<Tarefa> Listar();
    }
}
