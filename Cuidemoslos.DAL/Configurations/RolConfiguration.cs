using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Cuidemoslos.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cuidemoslos.DAL.Configurations;

public class RolConfiguration : IEntityTypeConfiguration<Rol>
{
    public void Configure(EntityTypeBuilder<Rol> b)
    {
        b.HasKey(x => x.RolId);
        b.Property(x => x.Nombre).HasMaxLength(50).IsRequired();
        b.Property(x => x.Descripcion).HasMaxLength(255);
    }
}

