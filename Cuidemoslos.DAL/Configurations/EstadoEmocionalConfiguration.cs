using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Cuidemoslos.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cuidemoslos.DAL.Configurations;

public class EstadoEmocionalConfiguration : IEntityTypeConfiguration<EstadoEmocional>
{
    public void Configure(EntityTypeBuilder<EstadoEmocional> b)
    {
        b.HasKey(x => x.EstadoId);
        b.Property(x => x.Valor).IsRequired();

        b.HasOne<Paciente>()
         .WithMany()
         .HasForeignKey(x => x.PacienteId)
         .OnDelete(DeleteBehavior.Cascade);

        b.HasIndex(x => new { x.PacienteId, x.Fecha });
    }
}

