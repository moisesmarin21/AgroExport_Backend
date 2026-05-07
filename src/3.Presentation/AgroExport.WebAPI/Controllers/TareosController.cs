using AgroExport.Application.DTOs;
using AgroExport.Domain.Common;
using AgroExport.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AgroExport.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Administrador del Sistema,Gerente,Supervisor de Laboratorio,Supervisor de Vivero,Supervisor de Campo")]
    public class TareosController : ControllerBase
    {
        private readonly ITareoService _tareoService;

        public TareosController(ITareoService tareoService)
        {
            _tareoService = tareoService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] PaginationParams pagination)
        {
            var result = await _tareoService.GetAllTareosAsync(pagination);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var tareo = await _tareoService.GetTareoByIdAsync(id);
            if (tareo == null) return NotFound("Tareo no encontrado");
            return Ok(tareo);
        }

        [HttpPost]
        [Authorize(Roles = "Administrador del Sistema,Gerente,Supervisor de Campo,Supervisor de Vivero,Supervisor de Laboratorio")]
        public async Task<IActionResult> Create([FromBody] NewTareoDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _tareoService.CreateTareoAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPatch("{id}/estado")]
        [Authorize(Roles = "Administrador del Sistema,Gerente")]
        public async Task<IActionResult> UpdateEstado(int id, [FromBody] string estado)
        {
            if (string.IsNullOrWhiteSpace(estado)) return BadRequest("El estado es requerido");
            
            var success = await _tareoService.UpdateTareoEstadoAsync(id, estado);
            if (!success) return NotFound("Tareo no encontrado");

            return NoContent();
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Administrador del Sistema,Gerente,Supervisor de Campo,Supervisor de Vivero,Supervisor de Laboratorio")]
        public async Task<IActionResult> Update(int id, [FromBody] NewTareoDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var success = await _tareoService.UpdateTareoAsync(id, dto);
            if (!success) return NotFound("Tareo no encontrado");

            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Administrador del Sistema,Gerente,Supervisor de Campo,Supervisor de Vivero,Supervisor de Laboratorio")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _tareoService.DeleteTareoAsync(id);
            if (!success) return NotFound("Tareo no encontrado");

            return NoContent();
        }
    }
}
