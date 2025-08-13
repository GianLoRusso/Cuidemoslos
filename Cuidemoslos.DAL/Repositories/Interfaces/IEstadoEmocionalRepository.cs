using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Cuidemoslos.Domain.Entities;

namespace Cuidemoslos.DAL.Repositories.Interfaces;

public interface IEstadoEmocionalRepository
{
    Task<bool> ExisteRegistroHoyAsync(Guid pacienteId, DateTime hoyUtc, CancellationToken ct);
    Task<int> InsertarAsync(EstadoEmocional estado, CancellationToken ct);
    Task<List<EstadoEmocional>> ObtenerAsync(Guid pacienteId, DateTime from, DateTime to, CancellationToken ct);
}

