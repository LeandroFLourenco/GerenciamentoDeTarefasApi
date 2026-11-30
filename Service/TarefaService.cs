using GerenciamentoDeTarefasApi.Domain;
using GerenciamentoDeTarefasApi.DTO;
using GerenciamentoDeTarefasApi.Repository;
using System;
using System.Collections.Generic;
using System.Text;

namespace GerenciamentoDeTarefasApi.Service
{
    public class TarefaService
    {
        private readonly TarefaRepository _repo;

        public TarefaService(TarefaRepository repo)
        {
            _repo = repo;
        }

        public Tarefa Criar(TarefaDTO tarefa)
        {
            if (string.IsNullOrEmpty(tarefa.Titulo) || tarefa.Titulo.Trim().Length < 5)
                throw new ArgumentException("O título não pode ser vazio e deve ter no mínimo 5 caracteres.");

            var obj = new Tarefa
            {
                Titulo = tarefa.Titulo.Trim(),
                Descricao = tarefa.Descricao,
                DataDeCriacao = DateTime.Now,
                DataDeConclusao = null,
                Status = Status.Pendente
            };            

            _repo.Inserir(obj);
            return obj;
        }

        public string AlterarStatus(int id, int novoStatus)
        {
            var tarefa = _repo.BuscarPorId(id);
            if (tarefa == null)
                return "Tarefa não encontrada.";

            if (tarefa.Status == Status.Concluida)
                return "Não é possível alterar o status de uma tarefa já concluída.";

            if (novoStatus < Status.Pendente || novoStatus > Status.Concluida)
                return "Status inválido. Apenas 1 a 3.";

            tarefa.Status = novoStatus;

            if (novoStatus == Status.Concluida)
                tarefa.DataDeConclusao = DateTime.Now;

            return "Status alterado com sucesso.";
        }

        public List<Tarefa> ListarAtivas()
        {
            var resultado = new List<Tarefa>();

            foreach (var tarefa in _repo.Listar())
            {
                if (tarefa.Status == Status.Pendente || tarefa.Status == Status.EmAndamento)
                {
                    resultado.Add(tarefa);
                }
            }

            return resultado;
        }

        public List<Tarefa> ListarConcluidas(DateTime inicio, DateTime fim)
        {
            if (inicio > fim)
                throw new ArgumentException("A data inicial não pode ser maior que a data final.");

            var resultado = new List<Tarefa>();

            foreach (var tarefa in _repo.Listar())
            {
                if (tarefa.Status == Status.Concluida
                    && tarefa.DataDeConclusao != null
                    && tarefa.DataDeConclusao.Value.Date >= inicio.Date
                    && tarefa.DataDeConclusao.Value.Date <= fim.Date)
                {
                    resultado.Add(tarefa);
                }
            }

            return resultado;
        }
    }
}
