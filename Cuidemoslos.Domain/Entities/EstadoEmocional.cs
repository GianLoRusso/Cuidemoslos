using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cuidemoslos.Domain.Entities;

public class EstadoEmocional
{
    public int EstadoId { get; set; }
    public Guid PacienteId { get; set; }
    public DateTime Fecha { get; set; }
    public int Valor { get; set; } // 1..5
}

