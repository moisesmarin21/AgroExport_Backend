using AgroExport.Application.DTOs;
using AgroExport.Domain.Common;
using AgroExport.Application.DTOs.Almacen;
using AgroExport.Domain.Common;
using AgroExport.Application.Interfaces.Repositories;
using AgroExport.Application.Interfaces.Services;
using AgroExport.Domain.Entities;
using AgroExport.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AgroExport.Application.Services
{
    public class MovimientoAlmacenService : IMovimientoAlmacenService
    {
        private readonly IMovimientoAlmacenRepository _movimientoRepository;
        private readonly IMaterialAlmacenRepository _materialRepository;

        public MovimientoAlmacenService(
            IMovimientoAlmacenRepository movimientoRepository, 
            IMaterialAlmacenRepository materialRepository)
        {
            _movimientoRepository = movimientoRepository;
            _materialRepository = materialRepository;
        }

        public async Task<PagedResult<MovimientoAlmacenDto>> GetAllMovimientosAsync(PaginationParams pagination)
        {
            var paged = await _movimientoRepository.GetPagedAsync(pagination);

            return new PagedResult<MovimientoAlmacenDto>
            {
                Items = paged.Items.Select(MapToDto).ToList(),
                TotalCount = paged.TotalCount,
                PageNumber = paged.PageNumber,
                PageSize = paged.PageSize
            };
        }

        public async Task<MovimientoAlmacenDto?> GetMovimientoByIdAsync(int id)
        {
            var mov = await _movimientoRepository.GetByIdAsync(id);
            if (mov == null) return null;
            return MapToDto(mov);
        }

        public async Task<MovimientoAlmacenDto?> CreateMovimientoAsync(NewMovimientoAlmacenDto dto)
        {
            await _movimientoRepository.BeginTransactionAsync();
            try
            {
                // 1. Get Material
            var material = await _materialRepository.GetByIdAsync(dto.MaterialAlmacenId);
            if (material == null) return null;

            // 2. Determine stock behavior (Strict validation)
            if (dto.TipoMovimiento.Equals("Salida", StringComparison.OrdinalIgnoreCase))
            {
                if (material.Stock < dto.Cantidad)
                {
                    // Not enough stock
                    return null;
                }
                material.Stock -= dto.Cantidad;
            }
            else if (dto.TipoMovimiento.Equals("Ingreso", StringComparison.OrdinalIgnoreCase))
            {
                material.Stock += dto.Cantidad;
            }
            else
            {
                return null; // Unknown type
            }

            // 3. Create Movimiento record
            var movimiento = new MovimientoAlmacen
            {
                Fecha = dto.Fecha.TimeOfDay == TimeSpan.Zero ? DateTime.Now : dto.Fecha,
                MaterialAlmacenId = dto.MaterialAlmacenId,
                AreaId = dto.AreaId,
                TipoMovimiento = dto.TipoMovimiento,
                Cantidad = dto.Cantidad,
                Observaciones = dto.Observaciones,
                UsuarioId = dto.UsuarioId,
                Activo = true
            };

            // 4. Update Material first (EF tracks these changes, we just ensure they are persisted)
            _materialRepository.Update(material);
            await _materialRepository.SaveChangesAsync();

            // 5. Save Movimiento
            var created = await _movimientoRepository.AddAsync(movimiento);

            await _movimientoRepository.CommitTransactionAsync();

            var reloaded = await _movimientoRepository.GetByIdAsync(created.Id);
            return MapToDto(reloaded!);
        }
        catch (Exception)
        {
            await _movimientoRepository.RollbackTransactionAsync();
            throw;
        }
    }

        private MovimientoAlmacenDto MapToDto(MovimientoAlmacen m)
        {
            return new MovimientoAlmacenDto
            {
                Id = m.Id,
                Fecha = m.Fecha,
                AreaId = m.AreaId,
                AreaNombre = m.Area?.Nombre ?? "N/A",
                MaterialAlmacenId = m.MaterialAlmacenId,
                MaterialAlmacenNombre = m.MaterialAlmacen?.Nombre ?? "Desconocido",
                TipoMovimiento = m.TipoMovimiento,
                Cantidad = m.Cantidad,
                Observaciones = m.Observaciones,
                UsuarioId = m.UsuarioId,
                UsuarioNombre = m.Usuario?.UserName ?? "Desconocido",
                Activo = m.Activo
            };
        }
    }
}

