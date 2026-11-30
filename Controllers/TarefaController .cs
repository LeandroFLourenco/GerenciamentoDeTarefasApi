using GerenciamentoDeTarefasApi.Domain;
using GerenciamentoDeTarefasApi.DTO;
using GerenciamentoDeTarefasApi.Service;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Text;

namespace GerenciamentoDeTarefasApi.Controllers
{
    [ApiController]
    [Route("api/tarefas")]
    public class TarefaController : ControllerBase
    {
        private readonly TarefaService _service;

        public TarefaController(TarefaService service)
        {
            _service = service;
        }

        [HttpPost]
        public IActionResult Criar([FromBody] TarefaDTO tarefa)
        {
            try
            {
                var criada = _service.Criar(tarefa);
                return StatusCode(201, criada);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        public IActionResult ListarAtivas()
        {
            return Ok(_service.ListarAtivas());
        }

        [HttpGet("concluidas")]
        public IActionResult ListarConcluidas(DateTime inicio, DateTime fim)
        {
            try
            {
                return Ok(_service.ListarConcluidas(inicio, fim));
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("{id}/status")]
        public IActionResult AlterarStatus(int id, int novoStatus)
        {
            try
            {
                return Ok(_service.AlterarStatus(id, novoStatus));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }        
    }
}
