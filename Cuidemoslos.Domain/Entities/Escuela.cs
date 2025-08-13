using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cuidemoslos.Domain.Entities;

public class Escuela
{
    public int EscuelaId { get; set; }
    public string Nombre { get; set; } = default!;
    public string Localidad { get; set; } = default!;
}

