using AgroExport.Application.DTOs;
using AgroExport.Domain.Common;
using AgroExport.Application.Interfaces;
using AgroExport.Application.Interfaces.Repositories;
using AgroExport.Application.Interfaces.Services;
using AgroExport.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AgroExport.Application.Services
{
    public class TareoService : ITareoService
    {
        private readonly ITareoRepository _tareoRepository;
        private readonly ITipoSueldoService _tipoSueldoService;

        public TareoService(ITareoRepository tareoRepository, ITipoSueldoService tipoSueldoService)
        {
            _tareoRepository = tareoRepository;
            _tipoSueldoService = tipoSueldoService;
        }

        public async Task<PagedResult<TareoDto>> GetAllTareosAsync(PaginationParams pagination)
        {
            var paged = await _tareoRepository.GetPagedAsync(pagination);

            // Usamos MapToTareoDto para asegurar consistencia en el mapeo (incluyendo Supervisor y detalles)
            var dtos = paged.Items.Select(x => {
                var dto = MapToTareoDto(x);
                // Refuerzo preventivo de Costo Total si viene en 0
                if (dto.TotalCosto == 0 && x.Detalles != null && x.Detalles.Any())
                {
                    dto.TotalCosto = x.Detalles.Sum(d => d.CostoTotal);
                }
                return dto;
            }).ToList();

            return new PagedResult<TareoDto>
            {
                Items = dtos,
                TotalCount = paged.TotalCount,
                PageNumber = paged.PageNumber,
                PageSize = paged.PageSize
            };
        }

        public async Task<TareoDto?> GetTareoByIdAsync(int id)
        {
            var tareo = await _tareoRepository.GetByIdAsync(id);
            if (tareo == null) return null;
            return MapToTareoDto(tareo);
        }

        public async Task<TareoDto> CreateTareoAsync(NewTareoDto tareoDto)
        {
            var tipoSueldos = await _tipoSueldoService.GetAllAsync();

            var tareo = new Tareo
            {
                Fecha = tareoDto.Fecha,
                SupervisorId = tareoDto.SupervisorId,
                Estado = (tareoDto.Estado == "Pagado") ? "Pagado" : "Pendiente",
                Detalles = tareoDto.Detalles.Select(d => new TareoDetalle
                {
                    TrabajadorId = d.TrabajadorId,
                    AreaId = d.AreaId,
                    ActividadId = d.ActividadId,
                    TipoSueldoId = d.TipoSueldoId,
                    HoraInicio = TimeSpan.Parse(d.HoraInicio),
                    HoraFin = TimeSpan.Parse(d.HoraFin),
                    HoraInicioRefrigerio = string.IsNullOrEmpty(d.HoraInicioRefrigerio) ? null : TimeSpan.Parse(d.HoraInicioRefrigerio),
                    HoraFinRefrigerio = string.IsNullOrEmpty(d.HoraFinRefrigerio) ? null : TimeSpan.Parse(d.HoraFinRefrigerio),
                    CantidadHoras = d.CantidadHoras,
                    RendimientoDestajo = d.RendimientoDestajo,
                    CostoPasaje = d.CostoPasaje,
                    CostoAlmuerzo = d.CostoAlmuerzo,
                    Tarifa = d.Tarifa,
                    Observaciones = d.Observaciones,
                    CostoTotal = CalcularCostoDetalle(d, tipoSueldos) + d.CostoPasaje + d.CostoAlmuerzo
                }).ToList()
            };

            tareo.TotalCosto = tareo.Detalles.Sum(d => d.CostoTotal);

            var createdTareo = await _tareoRepository.AddAsync(tareo);
            var reloadedTareo = await _tareoRepository.GetByIdAsync(createdTareo.Id);
            
            return MapToTareoDto(reloadedTareo!);
        }

        public async Task<bool> UpdateTareoEstadoAsync(int id, string estado)
        {
            var tareo = await _tareoRepository.GetByIdAsync(id);
            if (tareo == null) return false;

            tareo.Estado = (estado == "Pagado") ? "Pagado" : "Pendiente";
            await _tareoRepository.UpdateAsync(tareo);
            return true;
        }

        public async Task<bool> UpdateTareoAsync(int id, NewTareoDto tareoDto)
        {
            var tareo = await _tareoRepository.GetByIdAsync(id);
            if (tareo == null) return false;

            var tipoSueldos = await _tipoSueldoService.GetAllAsync();

            tareo.Fecha = tareoDto.Fecha;
            tareo.SupervisorId = tareoDto.SupervisorId;
            tareo.Estado = (tareoDto.Estado == "Pagado") ? "Pagado" : "Pendiente";

            var detallesActuales = tareo.Detalles.ToList();
            var nuevosDetalles = tareoDto.Detalles;

            foreach (var d in nuevosDetalles)
            {
                var detalleExistente = detallesActuales.FirstOrDefault(old => old.Id == d.Id && d.Id != 0);
                
                if (detalleExistente != null)
                {
                    detalleExistente.AreaId = d.AreaId;
                    detalleExistente.TipoSueldoId = d.TipoSueldoId;
                    detalleExistente.HoraInicio = TimeSpan.Parse(d.HoraInicio);
                    detalleExistente.HoraFin = TimeSpan.Parse(d.HoraFin);
                    detalleExistente.HoraInicioRefrigerio = string.IsNullOrEmpty(d.HoraInicioRefrigerio) ? null : TimeSpan.Parse(d.HoraInicioRefrigerio);
                    detalleExistente.HoraFinRefrigerio = string.IsNullOrEmpty(d.HoraFinRefrigerio) ? null : TimeSpan.Parse(d.HoraFinRefrigerio);
                    detalleExistente.CantidadHoras = d.CantidadHoras;
                    detalleExistente.RendimientoDestajo = d.RendimientoDestajo;
                    detalleExistente.CostoPasaje = d.CostoPasaje;
                    detalleExistente.CostoAlmuerzo = d.CostoAlmuerzo;
                    detalleExistente.Tarifa = d.Tarifa;
                    detalleExistente.Observaciones = d.Observaciones;
                    detalleExistente.CostoTotal = CalcularCostoDetalle(d, tipoSueldos) + d.CostoPasaje + d.CostoAlmuerzo;
                }
                else
                {
                    tareo.Detalles.Add(new TareoDetalle
                    {
                        TrabajadorId = d.TrabajadorId,
                        AreaId = d.AreaId,
                        ActividadId = d.ActividadId,
                        TipoSueldoId = d.TipoSueldoId,
                        HoraInicio = TimeSpan.Parse(d.HoraInicio),
                        HoraFin = TimeSpan.Parse(d.HoraFin),
                        HoraInicioRefrigerio = string.IsNullOrEmpty(d.HoraInicioRefrigerio) ? null : TimeSpan.Parse(d.HoraInicioRefrigerio),
                        HoraFinRefrigerio = string.IsNullOrEmpty(d.HoraFinRefrigerio) ? null : TimeSpan.Parse(d.HoraFinRefrigerio),
                        CantidadHoras = d.CantidadHoras,
                        RendimientoDestajo = d.RendimientoDestajo,
                        CostoPasaje = d.CostoPasaje,
                        CostoAlmuerzo = d.CostoAlmuerzo,
                        Tarifa = d.Tarifa,
                        Observaciones = d.Observaciones,
                        CostoTotal = CalcularCostoDetalle(d, tipoSueldos) + d.CostoPasaje + d.CostoAlmuerzo
                    });
                }
            }

            tareo.TotalCosto = tareo.Detalles.Sum(d => d.CostoTotal);

            await _tareoRepository.UpdateAsync(tareo);
            return true;
        }

        private decimal CalcularCostoDetalle(NewTareoDetalleDto d, IEnumerable<TipoSueldoDto> tipoSueldos)
        {
            var tipo = tipoSueldos.FirstOrDefault(t => t.Id == d.TipoSueldoId);
            if (tipo == null) return 0;

            var strUnidad = tipo.UnidadMedida?.ToLower() ?? "";
            
            if (strUnidad.Contains("hora"))
            {
                return d.CantidadHoras * d.Tarifa;
            }
            else if (strUnidad.Contains("kilo") || strUnidad.Contains("jaba") || strUnidad.Contains("unidad") || strUnidad.Contains("esqueje"))
            {
                return d.RendimientoDestajo * d.Tarifa;
            }
            else if (strUnidad.Contains("día") || strUnidad.Contains("dia") || strUnidad.Contains("jornal"))
            {
                return d.Tarifa;
            }

            if (d.RendimientoDestajo > 0) return d.RendimientoDestajo * d.Tarifa;
            if (d.CantidadHoras > 0 && d.Tarifa > 0) return d.CantidadHoras * d.Tarifa;

            return d.Tarifa;
        }

        private TareoDto MapToTareoDto(Tareo t)
        {
            return new TareoDto
            {
                Id = t.Id,
                Fecha = t.Fecha,
                SupervisorId = t.SupervisorId,
                SupervisorNombre = t.Supervisor?.UserName ?? "Desconocido",
                Estado = (t.Estado == "Pagado") ? "Pagado" : "Pendiente",
                TotalCosto = t.TotalCosto,
                Detalles = t.Detalles.Select(d => new TareoDetalleDto
                {
                    Id = d.Id,
                    TareoId = d.TareoId,
                    TrabajadorId = d.TrabajadorId,
                    TrabajadorNombre = $"{d.Trabajador?.Nombres} {d.Trabajador?.Apellidos}",
                    AreaId = d.AreaId,
                    AreaNombre = d.Area?.Nombre ?? "N/A",
                    ActividadId = d.ActividadId,
                    ActividadNombre = d.Actividad?.Nombre ?? "N/A",
                    TipoSueldoId = d.TipoSueldoId,
                    TipoSueldoNombre = d.TipoSueldo?.Nombre ?? "N/A",
                    HoraInicio = d.HoraInicio.ToString(@"hh\:mm"),
                    HoraFin = d.HoraFin.ToString(@"hh\:mm"),
                    HoraInicioRefrigerio = d.HoraInicioRefrigerio?.ToString(@"hh\:mm"),
                    HoraFinRefrigerio = d.HoraFinRefrigerio?.ToString(@"hh\:mm"),
                    CantidadHoras = d.CantidadHoras,
                    RendimientoDestajo = d.RendimientoDestajo,
                    CostoPasaje = d.CostoPasaje,
                    CostoAlmuerzo = d.CostoAlmuerzo,
                    Tarifa = d.Tarifa,
                    CostoTotal = d.CostoTotal,
                    Observaciones = d.Observaciones
                }).ToList()
            };
        }
        public async Task<bool> DeleteTareoAsync(int id)
        {
            var tareo = await _tareoRepository.GetByIdAsync(id);
            if (tareo == null) return false;

            await _tareoRepository.DeleteAsync(tareo);
            return true;
        }
    }
}

