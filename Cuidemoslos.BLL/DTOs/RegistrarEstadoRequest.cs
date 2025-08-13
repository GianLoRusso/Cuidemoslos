using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cuidemoslos.BLL.DTOs;

public record RegistrarEstadoRequest(Guid PacienteId, int Valor, string? Comentario);

