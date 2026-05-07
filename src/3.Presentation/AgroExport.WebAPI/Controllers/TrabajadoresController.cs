using AgroExport.Application.DTOs;
using AgroExport.Domain.Common;
using AgroExport.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AgroExport.WebApi.Controllers
{
    [ApiController]
    [Route("api/trabajadores")]
    [Authorize(Roles = "Administrador del Sistema")]
    public class TrabajadoresController : ControllerBase
    {
        private readonly ITrabajadorService _service;

        public TrabajadoresController(ITrabajadorService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] PaginationParams pagination)
        {
            return Ok(await _service.GetAllAsync(pagination));
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetList()
        {
            return Ok(await _service.GetAllAsync());
        }



        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var trabajador = await _service.GetByIdAsync(id);
            return trabajador == null ? NotFound() : Ok(trabajador);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateTrabajadorDto dto)
        {
            await _service.CreateAsync(dto);
            return Ok(new { message = "Trabajador creado correctamente" });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateTrabajadorDto dto)
        {
            await _service.UpdateAsync(id, dto);
            return Ok(new { message = "Trabajador actualizado" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return Ok(new { message = "Trabajador eliminado" });
        }
    }
}
