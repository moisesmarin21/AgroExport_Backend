using AgroExport.Application.DTOs;
using AgroExport.Domain.Common;
using AgroExport.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AgroExport.WebApi.Controllers
{
    [ApiController]
    [Route("api/tipos-sueldo")]
    [Authorize(Roles = "Administrador del Sistema,Gerente")]
    public class TiposSueldoController : ControllerBase
    {
        private readonly ITipoSueldoService _service;

        public TiposSueldoController(ITipoSueldoService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] PaginationParams pagination)
        {
            return Ok(await _service.GetPagedAsync(pagination));
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetList()
        {
            return Ok(await _service.GetAllAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var tipo = await _service.GetByIdAsync(id);
            return tipo == null ? NotFound() : Ok(tipo);
        }

        [Authorize(Roles = "Administrador del Sistema,Gerente")]
        [HttpPost]
        public async Task<IActionResult> Create(CreateTipoSueldoDto dto)
        {
            await _service.CreateAsync(dto);
            return Ok(new { message = "Tipo de sueldo creado correctamente" });
        }

        [Authorize(Roles = "Administrador del Sistema,Gerente")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateTipoSueldoDto dto)
        {
            await _service.UpdateAsync(id, dto);
            return Ok(new { message = "Tipo de sueldo actualizado" });
        }

        [Authorize(Roles = "Administrador del Sistema,Gerente")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return Ok(new { message = "Tipo de sueldo eliminado" });
        }
    }
}
