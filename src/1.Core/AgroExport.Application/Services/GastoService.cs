using AgroExport.Application.DTOs;
using AgroExport.Domain.Common;
using AgroExport.Application.DTOs.Gastos;
using AgroExport.Domain.Common;
using AgroExport.Application.Interfaces.Repositories;
using AgroExport.Application.Interfaces.Services;
using AgroExport.Domain.Entities;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AgroExport.Application.Services
{
    public class GastoService : IGastoService
    {
        private readonly IGastoRepository _gastoRepository;

        public GastoService(IGastoRepository gastoRepository)
        {
            _gastoRepository = gastoRepository;
        }

        public async Task<PagedResult<GastoDto>> GetAllGastosAsync(PaginationParams pagination)
        {
            var paged = await _gastoRepository.GetPagedAsync(pagination);

            return new PagedResult<GastoDto>
            {
                Items = paged.Items.Select(MapToGastoDto).ToList(),
                TotalCount = paged.TotalCount,
                PageNumber = paged.PageNumber,
                PageSize = paged.PageSize
            };
        }

        public async Task<GastoDto?> GetGastoByIdAsync(int id)
        {
            var gasto = await _gastoRepository.GetByIdAsync(id);
            if (gasto == null) return null;
            return MapToGastoDto(gasto);
        }

        public async Task<GastoDto> CreateGastoAsync(NewGastoDto newGastoDto)
        {
            // Business Logic: Recalculate totals to ensure data integrity
            decimal quantity = newGastoDto.Cantidad;
            decimal price = newGastoDto.CostoUnitario;
            decimal subtotal, igv, total;

            if (newGastoDto.IncluyeIgv)
            {
                total = quantity * price;
                subtotal = total / 1.18m;
                igv = total - subtotal;
            }
            else
            {
                subtotal = quantity * price;
                igv = subtotal * 0.18m;
                total = subtotal + igv;
            }

            var gasto = new Gasto
            {
                Fecha = newGastoDto.Fecha,
                CategoriaId = newGastoDto.CategoriaId,
                Descripcion = newGastoDto.Descripcion,
                UnidadMedida = newGastoDto.UnidadMedida,
                Cantidad = quantity,
                CostoUnitario = price,
                SubTotal = subtotal,
                Igv = igv,
                ImporteTotal = total,
                IncluyeIgv = newGastoDto.IncluyeIgv,
                Observaciones = newGastoDto.Observaciones,
                ProveedorId = newGastoDto.ProveedorId,
                Activo = true
            };

            var createdGasto = await _gastoRepository.AddAsync(gasto);
            var reloadedGasto = await _gastoRepository.GetByIdAsync(createdGasto.Id);
            return MapToGastoDto(reloadedGasto!);
        }

        public async Task<bool> UpdateGastoAsync(int id, UpdateGastoDto updateGastoDto)
        {
            var gasto = await _gastoRepository.GetByIdAsync(id);
            if (gasto == null) return false;

            // Business Logic: Recalculate totals
            decimal quantity = updateGastoDto.Cantidad;
            decimal price = updateGastoDto.CostoUnitario;
            decimal subtotal, igv, total;

            if (updateGastoDto.IncluyeIgv)
            {
                total = quantity * price;
                subtotal = total / 1.18m;
                igv = total - subtotal;
            }
            else
            {
                subtotal = quantity * price;
                igv = subtotal * 0.18m;
                total = subtotal + igv;
            }

            gasto.Fecha = updateGastoDto.Fecha;
            gasto.CategoriaId = updateGastoDto.CategoriaId;
            gasto.Descripcion = updateGastoDto.Descripcion;
            gasto.UnidadMedida = updateGastoDto.UnidadMedida;
            gasto.Cantidad = quantity;
            gasto.CostoUnitario = price;
            gasto.SubTotal = subtotal;
            gasto.Igv = igv;
            gasto.ImporteTotal = total;
            gasto.IncluyeIgv = updateGastoDto.IncluyeIgv;
            gasto.Observaciones = updateGastoDto.Observaciones;
            gasto.ProveedorId = updateGastoDto.ProveedorId;
            gasto.Activo = updateGastoDto.Activo;

            await _gastoRepository.UpdateAsync(gasto);
            return true;
        }

        public async Task<bool> DeleteGastoAsync(int id)
        {
            var gasto = await _gastoRepository.GetByIdAsync(id);
            if (gasto == null) return false;

            await _gastoRepository.DeleteAsync(gasto);
            return true;
        }

        private GastoDto MapToGastoDto(Gasto gasto)
        {
            return new GastoDto
            {
                Id = gasto.Id,
                Fecha = gasto.Fecha,
                CategoriaId = gasto.CategoriaId,
                CategoriaNombre = gasto.Categoria?.Nombre ?? "Desconocido",
                Descripcion = gasto.Descripcion,
                UnidadMedida = gasto.UnidadMedida,
                Cantidad = gasto.Cantidad,
                CostoUnitario = gasto.CostoUnitario,
                SubTotal = gasto.SubTotal,
                Igv = gasto.Igv,
                ImporteTotal = gasto.ImporteTotal,
                IncluyeIgv = gasto.IncluyeIgv,
                Observaciones = gasto.Observaciones,
                ProveedorId = gasto.ProveedorId,
                ProveedorRazonSocial = gasto.Proveedor?.RazonSocial ?? "N/A",
                Activo = gasto.Activo
            };
        }
    }
}


