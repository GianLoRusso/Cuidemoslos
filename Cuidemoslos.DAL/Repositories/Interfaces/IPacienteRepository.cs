using System;
using System.Threading;
using System.Threading.Tasks;

namespace Cuidemoslos.DAL.Repositories.Interfaces;

public interface IPacienteRepository
{
    Task<bool> ExistePacienteAsync(Guid pacienteId, CancellationToken ct);
}

