using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Cuidemoslos.BLL.DTOs;

namespace Cuidemoslos.BLL.Contracts;

public interface IMoodManager
{
    Task<int> RegistrarEstadoAsync(RegistrarEstadoRequest req, CancellationToken ct);
}

