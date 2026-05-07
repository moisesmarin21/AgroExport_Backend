using AgroExport.Application.DTOs;
using AgroExport.Domain.Common;
using AgroExport.Application.DTOs.Micropropagacion;
using AgroExport.Domain.Common;
using AgroExport.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AgroExport.WebAPI.Controllers
{
    [Route("api/micropropagacion")]
    [ApiController]
    [Authorize(Roles = "Administrador del Sistema,Gerente,Supervisor de Laboratorio")]
    public class LotesMicropropagacionController : ControllerBase
    {
        private readonly ILoteMicropropagacionService _loteService;

        public LotesMicropropagacionController(ILoteMicropropagacionService loteService)
        {
            _loteService = loteService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] PaginationParams pagination)
        {
            var result = await _loteService.GetAllLotesAsync(pagination);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var lote = await _loteService.GetLoteByIdAsync(id);
            if (lote == null)
                return NotFound();
            return Ok(lote);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] NewLoteMicropropagacionDto dto)
        {
            var lote = await _loteService.CreateLoteAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = lote.Id }, lote);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateLoteMicropropagacionDto dto)
        {
            var result = await _loteService.UpdateLoteAsync(id, dto);
            if (!result)
                return NotFound();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _loteService.DeleteLoteAsync(id);
            if (!result)
                return NotFound();
            return NoContent();
        }
    }
}

