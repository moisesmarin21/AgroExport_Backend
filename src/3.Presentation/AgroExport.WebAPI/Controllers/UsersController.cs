using AgroExport.Application.DTOs;
using AgroExport.Domain.Common;
using AgroExport.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AgroExport.WebApi.Controllers
{
    [ApiController]
    [Route("api/users")]
    [Authorize(Roles = "Administrador del Sistema")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _service;

        public UsersController(IUserService service)
        {
            _service = service;
        }

        [Authorize(Roles = "Administrador del Sistema,Usuario")]
        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] PaginationParams pagination)
        {
            return Ok(await _service.GetAllAsync(pagination));
        }

        [Authorize]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var user = await _service.GetByIdAsync(id);
            return user == null ? NotFound() : Ok(user);
        }

        [Authorize(Roles = "Administrador del Sistema")]
        [HttpPost]
        public async Task<IActionResult> Create(CreateUserDto dto)
        {
            await _service.CreateAsync(dto);
            return Ok(new { message = "Usuario creado correctamente" });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateUserDto dto)
        {
            await _service.UpdateAsync(id, dto);
            return Ok(new { message = "Usuario actualizado" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return Ok(new { message = "Usuario eliminado" });
        }
    }
}
