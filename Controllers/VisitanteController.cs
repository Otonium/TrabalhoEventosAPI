using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using EventosAPI.Applications.Services;
using EventosAPI.DTOs.VisitanteDto;
using EventosAPI.Exceptions;


namespace EventosAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VisitanteController : ControllerBase
    {
        private readonly VisitanteService _service;

        public VisitanteController(VisitanteService service)
        {
            _service = service;
        }

        // GET -> lista informações
        [HttpGet]
        public ActionResult<List<LerVisitanteDto>> Listar()
        {
            List<LerVisitanteDto> visitantes = _service.Listar();

            // retorna a lista de usuários, a partir da DTO de Services
            return Ok(visitantes); // OK - 200 - DEU CERTO
        }

        [HttpGet("{id}")]
        public ActionResult<LerVisitanteDto> ObterPorId(int id)
        {
            LerVisitanteDto visitante = _service.ObterPorId(id);

            if (visitante == null)
            {
                return NotFound(); // NÃO ENCONTRADO - StatusCode 404
            }

            return Ok(visitante);
        }

        [HttpGet("email/{email}")]
        public ActionResult<LerVisitanteDto> ObterPorEmail(string email)
        {
            LerVisitanteDto visitante = _service.ObterPorEmail(email);

            if (visitante == null)
            {
                return NotFound();
            }

            return Ok(visitante);
        }

        // POST - Envia dados 
        [HttpPost]
        public ActionResult<LerVisitanteDto> Adicionar(CriarVisitanteDto visitanteDto)
        {
            try
            {
                LerVisitanteDto visitanteCriado = _service.Adicionar(visitanteDto);

                return StatusCode(201, visitanteCriado);
            }
            catch (DomainException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // Realiza alterações de todos os dados
        [HttpPut("{id}")]
        public ActionResult<LerVisitanteDto> Atualizar(int id, CriarVisitanteDto visitanteDto)
        {
            try
            {
                LerVisitanteDto visitanteAtualizado = _service.Atualizar(id, visitanteDto);

                return StatusCode(200, visitanteAtualizado);
            }
            catch (DomainException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // Remove os dados
        // no nosso banco o delete vai inativar o usuário
        // por conta da trigger (processo chamado de soft delete)
        [HttpDelete("{id}")]
        public ActionResult Remover(int id)
        {
            try
            {
                _service.Remover(id);
                return NoContent();
            }
            catch (DomainException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}