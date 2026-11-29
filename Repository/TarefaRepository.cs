using GerenciamentoDeTarefasApi.Domain;
using GerenciamentoDeTarefasApi.Interface;
using System;
using System.Collections.Generic;
using System.Text;

namespace GerenciamentoDeTarefasApi.Repository
{
    public class TarefaRepository : ITarefaRepository
    {
        private readonly List<Tarefa> _tarefas = new();
        private int _proximoId = 1;

        public void Inserir(Tarefa tarefa)
        {
            tarefa.Id = _proximoId++;
            _tarefas.Add(tarefa);
        }

        public Tarefa? BuscarPorId(int id)
        {
            foreach (var tarefa in _tarefas)
            {
                if (tarefa.Id == id)
                {
                    return tarefa;
                }
            }

            return null;
        }

        public List<Tarefa> Listar()
        {
            return _tarefas.ToList();
        }        
    }
}
