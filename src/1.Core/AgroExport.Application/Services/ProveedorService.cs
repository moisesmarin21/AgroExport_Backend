using AgroExport.Application.DTOs;
using AgroExport.Domain.Common;
using AgroExport.Application.Interfaces;
using AgroExport.Domain.Entities;
using AgroExport.Domain.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;

namespace AgroExport.Application.Services
{
    public class ProveedorService : IProveedorService
    {
        private readonly IProveedorRepository _repository;

        public ProveedorService(IProveedorRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<ProveedorDto>> GetAllAsync()
        {
            var proveedores = await _repository.GetAllAsync();

            return proveedores.Select(p => new ProveedorDto
            {
                Id = p.Id,
                Responsable = p.Responsable,
                Ruc = p.Ruc,
                NroCuenta = p.NroCuenta,
                RazonSocial = p.RazonSocial,
                Banco = p.Banco,
                Ggngln = p.Ggngln,
                Clp = p.Clp,
                Estado = p.Estado
            });
        }

        public async Task<PagedResult<ProveedorDto>> GetPagedAsync(PaginationParams pagination)
        {
            var paged = await _repository.GetPagedAsync(pagination);

            return new PagedResult<ProveedorDto>
            {
                Items = paged.Items.Select(p => new ProveedorDto
                {
                    Id = p.Id,
                    Responsable = p.Responsable,
                    Ruc = p.Ruc,
                    NroCuenta = p.NroCuenta,
                    RazonSocial = p.RazonSocial,
                    Banco = p.Banco,
                    Ggngln = p.Ggngln,
                    Clp = p.Clp,
                    Estado = p.Estado
                }).ToList(),
                TotalCount = paged.TotalCount,
                PageNumber = paged.PageNumber,
                PageSize = paged.PageSize
            };
        }

        public async Task<ProveedorDto?> GetByIdAsync(int id)
        {
            var proveedor = await _repository.GetByIdAsync(id);
            if (proveedor == null) return null;

            return new ProveedorDto
            {
                Id = proveedor.Id,
                Responsable = proveedor.Responsable,
                Ruc = proveedor.Ruc,
                NroCuenta = proveedor.NroCuenta,
                RazonSocial = proveedor.RazonSocial,
                Banco = proveedor.Banco,
                Ggngln = proveedor.Ggngln,
                Clp = proveedor.Clp,
                Estado = proveedor.Estado
            };
        }

        public async Task CreateAsync(CreateProveedorDto dto)
        {
            var proveedor = new Proveedor
            {
                Responsable = dto.Responsable,
                Ruc = dto.Ruc,
                NroCuenta = dto.NroCuenta,
                RazonSocial = dto.RazonSocial,
                Banco = dto.Banco,
                Ggngln = dto.Ggngln,
                Clp = dto.Clp,
                Estado = dto.Estado
            };

            await _repository.AddAsync(proveedor);
            await _repository.SaveChangesAsync();
        }

        public async Task UpdateAsync(int id, UpdateProveedorDto dto)
        {
            var proveedor = await _repository.GetByIdAsync(id)
                ?? throw new Exception("Proveedor no encontrado");

            proveedor.Responsable = dto.Responsable;
            proveedor.Ruc = dto.Ruc;
            proveedor.NroCuenta = dto.NroCuenta;
            proveedor.RazonSocial = dto.RazonSocial;
            proveedor.Banco = dto.Banco;
            proveedor.Ggngln = dto.Ggngln;
            proveedor.Clp = dto.Clp;
            proveedor.Estado = dto.Estado;

            _repository.Update(proveedor);
            await _repository.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var proveedor = await _repository.GetByIdAsync(id)
                ?? throw new Exception("Proveedor no encontrado");

            _repository.Delete(proveedor);
            await _repository.SaveChangesAsync();
        }
    }
}
