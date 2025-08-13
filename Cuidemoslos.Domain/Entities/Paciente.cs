using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cuidemoslos.Domain.Entities;

public class Paciente
{
    public Guid UserId { get; set; }                 // FK a Usuario
    public string CodigoInstitucion { get; set; } = default!;
    public int EscuelaId { get; set; }
}

