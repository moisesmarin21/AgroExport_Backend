using AgroExport.Application.DTOs;
using AgroExport.Domain.Common;
using AgroExport.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AgroExport.WebAPI.Controllers
{
    [ApiController]
    [Route("api/materiales-almacen")]
    [Authorize(Roles = "Administrador del Sistema,Gerente,Supervisor de Laboratorio,Supervisor de Vivero")]
    public class MaterialesAlmacenController : ControllerBase
    {
        private readonly IMaterialAlmacenService _service;

        public MaterialesAlmacenController(IMaterialAlmacenService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] PaginationParams pagination)
        {
            var data = await _service.GetPagedAsync(pagination);
            return Ok(data);
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetList()
        {
            var data = await _service.GetAllAsync();
            return Ok(data);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var data = await _service.GetByIdAsync(id);
            if (data == null) return NotFound();
            return Ok(data);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateMaterialAlmacenDto dto)
        {
            await _service.CreateAsync(dto);
            return Ok();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateMaterialAlmacenDto dto)
        {
            await _service.UpdateAsync(id, dto);
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return Ok();
        }
    }
}
