using AgroExport.Application.DTOs;
using AgroExport.Domain.Common;
using AgroExport.Application.DTOs.Micropropagacion;
using AgroExport.Domain.Common;
using AgroExport.Application.Interfaces.Repositories;
using AgroExport.Application.Interfaces.Services;
using AgroExport.Domain.Entities;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AgroExport.Application.Services
{
    public class LoteMicropropagacionService : ILoteMicropropagacionService
    {
        private readonly ILoteMicropropagacionRepository _loteRepository;

        public LoteMicropropagacionService(ILoteMicropropagacionRepository loteRepository)
        {
            _loteRepository = loteRepository;
        }

        public async Task<PagedResult<LoteMicropropagacionDto>> GetAllLotesAsync(PaginationParams pagination)
        {
            var paged = await _loteRepository.GetPagedAsync(pagination);

            return new PagedResult<LoteMicropropagacionDto>
            {
                Items = paged.Items.Select(MapToDto).ToList(),
                TotalCount = paged.TotalCount,
                PageNumber = paged.PageNumber,
                PageSize = paged.PageSize
            };
        }

        public async Task<LoteMicropropagacionDto?> GetLoteByIdAsync(int id)
        {
            var lote = await _loteRepository.GetByIdAsync(id);
            if (lote == null) return null;
            return MapToDto(lote);
        }

        public async Task<LoteMicropropagacionDto> CreateLoteAsync(NewLoteMicropropagacionDto dto)
        {
            var lote = new LoteMicropropagacion
            {
                CodigoLote = dto.CodigoLote,
                FechaInicio = dto.FechaInicio,
                EsquejeId = dto.EsquejeId,
                ContenedorId = dto.ContenedorId,
                Fase = dto.Fase,
                MedioCultivo = dto.MedioCultivo,
                CantidadInicial = dto.CantidadInicial,
                Activo = true
            };

            var createdLote = await _loteRepository.AddAsync(lote);
            var reloadedLote = await _loteRepository.GetByIdAsync(createdLote.Id);
            return MapToDto(reloadedLote!);
        }

        public async Task<bool> UpdateLoteAsync(int id, UpdateLoteMicropropagacionDto dto)
        {
            var lote = await _loteRepository.GetByIdAsync(id);
            if (lote == null) return false;

            lote.CodigoLote = dto.CodigoLote;
            lote.FechaInicio = dto.FechaInicio;
            lote.EsquejeId = dto.EsquejeId;
            lote.ContenedorId = dto.ContenedorId;
            lote.Fase = dto.Fase;
            lote.MedioCultivo = dto.MedioCultivo;
            lote.CantidadInicial = dto.CantidadInicial;
            lote.Activo = dto.Activo;

            await _loteRepository.UpdateAsync(lote);
            return true;
        }

        public async Task<bool> DeleteLoteAsync(int id)
        {
            var lote = await _loteRepository.GetByIdAsync(id);
            if (lote == null) return false;

            await _loteRepository.DeleteAsync(lote);
            return true;
        }

        private LoteMicropropagacionDto MapToDto(LoteMicropropagacion lote)
        {
            return new LoteMicropropagacionDto
            {
                Id = lote.Id,
                CodigoLote = lote.CodigoLote,
                FechaInicio = lote.FechaInicio,
                EsquejeId = lote.EsquejeId,
                EsquejeVariedad = lote.Esqueje?.Variedad ?? "Desconocido",
                ContenedorId = lote.ContenedorId,
                ContenedorNombre = lote.Contenedor?.Nombre ?? "Desconocido",
                Fase = lote.Fase,
                MedioCultivo = lote.MedioCultivo,
                CantidadInicial = lote.CantidadInicial,
                Activo = lote.Activo
            };
        }
    }
}

