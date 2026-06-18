using System;
using System.Collections.Generic;
using CodeLaarDeCor.API.Domains;
using Microsoft.EntityFrameworkCore;

namespace CodeLaarDeCor.API.Context;

public partial class LaarDeCorContext : DbContext
{
    public LaarDeCorContext()
    {
    }

    public LaarDeCorContext(DbContextOptions<LaarDeCorContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Categoria> Categorias { get; set; }

    public virtual DbSet<Decoracao> Decoracaos { get; set; }

    public virtual DbSet<DecoracaoImagen> DecoracaoImagens { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Categoria>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Categori__3214EC07D6F755A4");
        });

        modelBuilder.Entity<Decoracao>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Decoraca__3214EC07A253A94E");

            entity.HasMany(d => d.Categoria).WithMany(p => p.Decoracaos)
                .UsingEntity<Dictionary<string, object>>(
                    "DecoracaoCategoria",
                    r => r.HasOne<Categoria>().WithMany()
                        .HasForeignKey("CategoriaId")
                        .HasConstraintName("FK_DecoracaoCategorias_Categorias"),
                    l => l.HasOne<Decoracao>().WithMany()
                        .HasForeignKey("DecoracaoId")
                        .HasConstraintName("FK_DecoracaoCategorias_Decoracao"),
                    j =>
                    {
                        j.HasKey("DecoracaoId", "CategoriaId").HasName("PK__Decoraca__6BDC5B7C4E2A7A60");
                        j.ToTable("DecoracaoCategorias");
                    });
        });

        modelBuilder.Entity<DecoracaoImagen>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Decoraca__3214EC07AFF00AB7");

            entity.HasOne(d => d.Decoracao).WithMany(p => p.DecoracaoImagens).HasConstraintName("FK_DecoracaoImagens_Decoracao");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Usuarios__3214EC07F90F4052");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
