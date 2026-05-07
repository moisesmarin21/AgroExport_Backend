using AgroExport.Application.DTOs;
using AgroExport.Domain.Common;
using AgroExport.Application.DTOs.Gastos;
using AgroExport.Domain.Common;
using AgroExport.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AgroExport.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Administrador del Sistema,Gerente,Contador General")]
    public class GastosController : ControllerBase
    {
        private readonly IGastoService _gastoService;

        public GastosController(IGastoService gastoService)
        {
            _gastoService = gastoService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] PaginationParams pagination)
        {
            var result = await _gastoService.GetAllGastosAsync(pagination);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var gasto = await _gastoService.GetGastoByIdAsync(id);
            if (gasto == null)
                return NotFound();
            return Ok(gasto);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] NewGastoDto dto)
        {
            var gasto = await _gastoService.CreateGastoAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = gasto.Id }, gasto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateGastoDto dto)
        {
            var result = await _gastoService.UpdateGastoAsync(id, dto);
            if (!result)
                return NotFound();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _gastoService.DeleteGastoAsync(id);
            if (!result)
                return NotFound();
            return NoContent();
        }
    }
}

