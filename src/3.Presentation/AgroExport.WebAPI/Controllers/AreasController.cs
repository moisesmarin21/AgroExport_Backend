using AgroExport.Application.DTOs;
using AgroExport.Domain.Common;
using AgroExport.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AgroExport.WebAPI.Controllers
{
    [ApiController]
    [Route("api/areas")]
    [Authorize(Roles = "Administrador del Sistema,Gerente,Supervisor de Laboratorio,Supervisor de Vivero,Contador General")]
    public class AreasController : ControllerBase
    {
        private readonly IAreaService _service;

        public AreasController(IAreaService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] PaginationParams pagination)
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
            var area = await _service.GetByIdAsync(id);
            return area == null ? NotFound() : Ok(area);
        }

        [Authorize(Roles = "Administrador del Sistema,Gerente")]
        [HttpPost]
        public async Task<IActionResult> Create(CreateAreaDto dto)
        {
            await _service.CreateAsync(dto);
            return Ok(new { message = "Área creada correctamente" });
        }

        [Authorize(Roles = "Administrador del Sistema,Gerente")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateAreaDto dto)
        {
            await _service.UpdateAsync(id, dto);
            return Ok(new { message = "Área actualizada" });
        }

        [Authorize(Roles = "Administrador del Sistema,Gerente")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return Ok(new { message = "Área eliminada" });
        }
    }
}
