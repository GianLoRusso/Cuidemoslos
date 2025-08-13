using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cuidemoslos.Domain.Entities;

public class Usuario
{
    public Guid UserId { get; set; } = Guid.NewGuid();
    public string Nombre { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string PasswordHash { get; set; } = default!;
    public DateTime FechaNacimiento { get; set; }
    public int RoleId { get; set; }
}

