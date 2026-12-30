using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Filmbewertung.Models;

public partial class NetdbContext : DbContext
{


    public NetdbContext(DbContextOptions<NetdbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Film> Films { get; set; }

    public virtual DbSet<FilmAbstimmung> FilmAbstimmungs { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Film>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Film__3214EC27A258BDA9");

            entity.ToTable("Film");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Titel)
                .HasMaxLength(100)
                .HasColumnName("TITEL");
        });

        modelBuilder.Entity<FilmAbstimmung>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__FilmAbst__3214EC27220751AD");

            entity.ToTable("FilmAbstimmung");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.FilmId).HasColumnName("FilmID");
            entity.Property(e => e.Note).HasMaxLength(15);

            entity.HasOne(d => d.Film).WithMany(p => p.FilmAbstimmungs)
                .HasForeignKey(d => d.FilmId)
                .HasConstraintName("FK_FILM");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
