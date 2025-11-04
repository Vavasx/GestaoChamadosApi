using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace GestaoChamadosApi.Models;

public partial class ProjetoContext : DbContext
{
    public ProjetoContext()
    {
    }

    public ProjetoContext(DbContextOptions<ProjetoContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Categoria> Categorias { get; set; }

    public virtual DbSet<Chamado> Chamados { get; set; }

    public virtual DbSet<HistoricoChamado> HistoricoChamados { get; set; }

    public virtual DbSet<Solucao> Solucaos { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Categoria>(entity =>
        {
            entity.HasKey(e => e.IdCategoria).HasName("PK__Categori__CD54BC5AEFD88FB5");
            
            entity.ToTable("Categoria"); // Mapeia a classe "Categoria" para a tabela "Categoria"

            entity.HasIndex(e => e.NomeCategoria, "UQ__Categori__9F7AA1759BB3D54B").IsUnique();

            entity.Property(e => e.IdCategoria).HasColumnName("id_categoria");
            entity.Property(e => e.Descricao)
                .IsUnicode(false)
                .HasColumnName("descricao");
            entity.Property(e => e.NomeCategoria)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("nome_categoria");
        });

        modelBuilder.Entity<Chamado>(entity =>
        {
            entity.HasKey(e => e.IdChamado).HasName("PK__Chamado__FB9E7C1E70C242EC");

            entity.ToTable("Chamado");

            entity.Property(e => e.IdChamado).HasColumnName("id_chamado");
            entity.Property(e => e.DataAbertura)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("data_abertura");
            entity.Property(e => e.DataFechamento)
                .HasColumnType("datetime")
                .HasColumnName("data_fechamento");
            entity.Property(e => e.Descricao)
                .IsUnicode(false)
                .HasColumnName("descricao");
            entity.Property(e => e.IdCategoria).HasColumnName("id_categoria");
            entity.Property(e => e.IdUsuario).HasColumnName("id_usuario");
            entity.Property(e => e.Prioridade)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("Média")
                .HasColumnName("prioridade");
            entity.Property(e => e.Status)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("Aberto")
                .HasColumnName("status");

            entity.HasOne(d => d.IdCategoriaNavigation).WithMany(p => p.Chamados)
                .HasForeignKey(d => d.IdCategoria)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Chamado__id_cate__44FF419A");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.Chamados)
                .HasForeignKey(d => d.IdUsuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Chamado__id_usua__440B1D61");
        });

        modelBuilder.Entity<HistoricoChamado>(entity =>
        {
            entity.HasKey(e => e.IdHistorico).HasName("PK__Historic__76E62AC35C7D8B42");

            entity.ToTable("Historico_Chamado");

            entity.Property(e => e.IdHistorico).HasColumnName("id_historico");
            entity.Property(e => e.DataModificacao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("data_modificacao");
            entity.Property(e => e.IdChamado).HasColumnName("id_chamado");
            entity.Property(e => e.ModificadoPor).HasColumnName("modificado_por");
            entity.Property(e => e.StatusAnterior)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("status_anterior");
            entity.Property(e => e.StatusNovo)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("status_novo");

            entity.HasOne(d => d.IdChamadoNavigation).WithMany(p => p.HistoricoChamados)
                .HasForeignKey(d => d.IdChamado)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Historico__id_ch__5070F446");

            entity.HasOne(d => d.ModificadoPorNavigation).WithMany(p => p.HistoricoChamados)
                .HasForeignKey(d => d.ModificadoPor)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Historico__modif__5165187F");
        });

        modelBuilder.Entity<Solucao>(entity =>
        {
            entity.HasKey(e => e.IdSolucao).HasName("PK__Solucao__B9157F5B9CC36A5E");

            entity.ToTable("Solucao");

            entity.HasIndex(e => e.IdChamado, "UQ__Solucao__FB9E7C1F00347369").IsUnique();

            entity.Property(e => e.IdSolucao).HasColumnName("id_solucao");
            entity.Property(e => e.DataResolucao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("data_resolucao");
            entity.Property(e => e.Descricao)
                .IsUnicode(false)
                .HasColumnName("descricao");
            entity.Property(e => e.IdChamado).HasColumnName("id_chamado");
            entity.Property(e => e.ResolvidoPor).HasColumnName("resolvido_por");

            entity.HasOne(d => d.IdChamadoNavigation).WithOne(p => p.Solucao)
                .HasForeignKey<Solucao>(d => d.IdChamado)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Solucao__id_cham__49C3F6B7");

            entity.HasOne(d => d.ResolvidoPorNavigation).WithMany(p => p.Solucaos)
                .HasForeignKey(d => d.ResolvidoPor)
                .HasConstraintName("FK__Solucao__resolvi__4AB81AF0");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.IdUsuario).HasName("PK__Usuario__4E3E04AD06338439");

            entity.ToTable("Usuario");

            entity.HasIndex(e => e.Email, "UQ__Usuario__AB6E6164C5FA4923").IsUnique();

            entity.Property(e => e.IdUsuario).HasColumnName("id_usuario");
            entity.Property(e => e.DataCadastro)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("data_cadastro");
            entity.Property(e => e.Departamento)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("departamento");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("email");
            entity.Property(e => e.Nome)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("nome");
            entity.Property(e => e.Senha)
                .HasMaxLength(64)
                .HasColumnName("senha");
            entity.Property(e => e.Tipo)
                .HasMaxLength(12)
                .IsUnicode(false)
                .HasColumnName("tipo");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
