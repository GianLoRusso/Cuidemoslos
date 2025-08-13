using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cuidemoslos.Services.Abstractions;
public interface IClock { DateTime UtcNow { get; } }

