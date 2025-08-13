using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cuidemoslos.Domain.Entities;

public class Rol
{
    public int RolId { get; set; }
    public string Nombre { get; set; } = default!;
    public string? Descripcion { get; set; }
}

