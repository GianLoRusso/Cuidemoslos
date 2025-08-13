using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Cuidemoslos.DAL.Context;
using Cuidemoslos.DAL.Repositories.Interfaces;
using Cuidemoslos.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Cuidemoslos.DAL.Repositories.EfCore;

public class EstadoEmocionalRepository : IEstadoEmocionalRepository
{
    private readonly AppDbContext _db;
    public EstadoEmocionalRepository(AppDbContext db) => _db = db;

    public Task<bool> ExisteRegistroHoyAsync(Guid pacienteId, DateTime hoyUtc, CancellationToken ct)
        => _db.EstadosEmocionales.AnyAsync(e =>
            e.PacienteId == pacienteId && e.Fecha.Date == hoyUtc.Date, ct);

    public async Task<int> InsertarAsync(EstadoEmocional estado, CancellationToken ct)
    {
        _db.EstadosEmocionales.Add(estado);
        await _db.SaveChangesAsync(ct);
        return estado.EstadoId;
    }

    public Task<List<EstadoEmocional>> ObtenerAsync(Guid pacienteId, DateTime from, DateTime to, CancellationToken ct)
        => _db.EstadosEmocionales
              .Where(e => e.PacienteId == pacienteId && e.Fecha >= from && e.Fecha < to)
              .OrderBy(e => e.Fecha)
              .ToListAsync(ct);
}

