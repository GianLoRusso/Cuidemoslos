using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Cuidemoslos.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cuidemoslos.DAL.Configurations;

public class EscuelaConfiguration : IEntityTypeConfiguration<Escuela>
{
    public void Configure(EntityTypeBuilder<Escuela> b)
    {
        b.HasKey(x => x.EscuelaId);
        b.Property(x => x.Nombre).HasMaxLength(100).IsRequired();
        b.Property(x => x.Localidad).HasMaxLength(100).IsRequired();
    }
}

