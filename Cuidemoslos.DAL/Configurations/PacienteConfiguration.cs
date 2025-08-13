using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Cuidemoslos.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cuidemoslos.DAL.Configurations;

public class PacienteConfiguration : IEntityTypeConfiguration<Paciente>
{
    public void Configure(EntityTypeBuilder<Paciente> b)
    {
        b.HasKey(x => x.UserId);
        b.Property(x => x.CodigoInstitucion).HasMaxLength(50).IsRequired();

        b.HasOne<Escuela>()
         .WithMany()
         .HasForeignKey(x => x.EscuelaId)
         .OnDelete(DeleteBehavior.Restrict);
    }
}

