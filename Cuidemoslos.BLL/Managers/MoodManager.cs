using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Cuidemoslos.BLL.Contracts;
using Cuidemoslos.BLL.DTOs;
using Cuidemoslos.DAL.Repositories.Interfaces;
using Cuidemoslos.Domain.Entities;
using Cuidemoslos.Services.Abstractions;

namespace Cuidemoslos.BLL.Managers;

public class MoodManager : IMoodManager
{
    private readonly IPacienteRepository _pacientes;
    private readonly IEstadoEmocionalRepository _estados;
    private readonly IClock _clock;

    public MoodManager(IPacienteRepository pacientes,
                       IEstadoEmocionalRepository estados,
                       IClock clock)
    {
        _pacientes = pacientes;
        _estados = estados;
        _clock = clock;
    }

    public async Task<int> RegistrarEstadoAsync(RegistrarEstadoRequest req, CancellationToken ct)
    {
        if (req.Valor is < 1 or > 5)
            throw new ArgumentOutOfRangeException(nameof(req.Valor), "El valor debe estar entre 1 y 5.");

        if (!await _pacientes.ExistePacienteAsync(req.PacienteId, ct))
            throw new InvalidOperationException("Paciente inexistente.");

        var hoy = _clock.UtcNow;
        var yaExiste = await _estados.ExisteRegistroHoyAsync(req.PacienteId, hoy, ct);
        if (yaExiste) throw new InvalidOperationException("Ya existe un registro para hoy.");

        var estado = new EstadoEmocional
        {
            PacienteId = req.PacienteId,
            Fecha = hoy,
            Valor = req.Valor
        };

        return await _estados.InsertarAsync(estado, ct);
    }
}

