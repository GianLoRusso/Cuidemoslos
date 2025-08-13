using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Cuidemoslos.DAL.Context;
using Cuidemoslos.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Cuidemoslos.DAL.Repositories.EfCore;

public class PacienteRepository : IPacienteRepository
{
    private readonly AppDbContext _db;
    public PacienteRepository(AppDbContext db) => _db = db;

    public Task<bool> ExistePacienteAsync(Guid pacienteId, CancellationToken ct)
        => _db.Pacientes.AnyAsync(p => p.UserId == pacienteId, ct);
}

