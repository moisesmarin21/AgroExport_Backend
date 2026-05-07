using AgroExport.Application.DTOs;
using AgroExport.Domain.Common;
using AgroExport.Application.DTOs.Almacen;
using AgroExport.Domain.Common;
using AgroExport.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;

namespace AgroExport.WebAPI.Controllers
{
    [Route("api/movimientos-almacen")]
    [ApiController]
    [Authorize(Roles = "Administrador del Sistema,Gerente,Supervisor de Laboratorio,Supervisor de Vivero")]
    public class MovimientosAlmacenController : ControllerBase
    {
        private readonly IMovimientoAlmacenService _movimientoService;

        public MovimientosAlmacenController(IMovimientoAlmacenService movimientoService)
        {
            _movimientoService = movimientoService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] PaginationParams pagination)
        {
            var result = await _movimientoService.GetAllMovimientosAsync(pagination);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var movimiento = await _movimientoService.GetMovimientoByIdAsync(id);
            if (movimiento == null)
                return NotFound();
            return Ok(movimiento);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] NewMovimientoAlmacenDto dto)
        {
            var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(userIdString, out int userId))
            {
                dto.UsuarioId = userId;
            }

            var result = await _movimientoService.CreateMovimientoAsync(dto);
            if (result == null)
                return BadRequest("No se pudo crear el movimiento. Verifique el Stock y el ID del Material.");
            return Ok(result);
        }
    }
}

