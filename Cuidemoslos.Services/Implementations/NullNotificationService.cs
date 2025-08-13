using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Cuidemoslos.Services.Abstractions;

namespace Cuidemoslos.Services.Implementations;

public class NullNotificationService : INotificationService
{
    public Task EnviarNotificacionProfesionalAsync(Guid pacienteId, string mensaje, CancellationToken ct)
        => Task.CompletedTask;
}

