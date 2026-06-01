using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace VeterinariaAPI.Models;

public partial class ModeloVeterinariaSanMartinContext : DbContext
{
    public ModeloVeterinariaSanMartinContext()
    {
    }

    public ModeloVeterinariaSanMartinContext(DbContextOptions<ModeloVeterinariaSanMartinContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Citum> Cita { get; set; }

    public virtual DbSet<DetalleHistoriaClinica> DetalleHistoriaClinicas { get; set; }

    public virtual DbSet<HistoriaClinica> HistoriaClinicas { get; set; }

    public virtual DbSet<Mascotum> Mascota { get; set; }

    public virtual DbSet<Persona> Personas { get; set; }

    public virtual DbSet<Rol> Rols { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=TEAKBLAZE\\SQLEXPRESS;Initial Catalog=ModeloVeterinariaSanMartin;Integrated Security=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Citum>(entity =>
        {
            entity.HasKey(e => e.IdCita).HasName("PK__Cita__394B0202EB29138B");

            entity.Property(e => e.IdCita).ValueGeneratedNever();
            entity.Property(e => e.Estado)
                .HasMaxLength(45)
                .IsUnicode(false);
            entity.Property(e => e.FechaHora)
                .HasColumnType("datetime")
                .HasColumnName("Fecha_Hora");
            entity.Property(e => e.Motivo)
                .HasMaxLength(45)
                .IsUnicode(false);

            entity.HasOne(d => d.MascotaNavigation).WithMany(p => p.Cita)
                .HasForeignKey(d => d.Mascota)
                .HasConstraintName("FK__Cita__Mascota__571DF1D5");

            entity.HasOne(d => d.VeterinarioNavigation).WithMany(p => p.Cita)
                .HasForeignKey(d => d.Veterinario)
                .HasConstraintName("FK__Cita__Veterinari__5812160E");
        });

        modelBuilder.Entity<DetalleHistoriaClinica>(entity =>
        {
            entity.HasKey(e => e.IdDetalle).HasName("PK__Detalle___E43646A50658035B");

            entity.ToTable("Detalle_Historia_Clinica");

            entity.Property(e => e.IdDetalle).ValueGeneratedNever();
            entity.Property(e => e.Diagnostico)
                .HasMaxLength(45)
                .IsUnicode(false);
            entity.Property(e => e.Fecha).HasColumnType("datetime");
            entity.Property(e => e.Tratamiento)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.CitaNavigation).WithMany(p => p.DetalleHistoriaClinicas)
                .HasForeignKey(d => d.Cita)
                .HasConstraintName("FK__Detalle_Hi__Cita__5CD6CB2B");

            entity.HasOne(d => d.HistoriaClinicaNavigation).WithMany(p => p.DetalleHistoriaClinicas)
                .HasForeignKey(d => d.HistoriaClinica)
                .HasConstraintName("FK__Detalle_H__Histo__5AEE82B9");

            entity.HasOne(d => d.VeterinarioNavigation).WithMany(p => p.DetalleHistoriaClinicas)
                .HasForeignKey(d => d.Veterinario)
                .HasConstraintName("FK__Detalle_H__Veter__5BE2A6F2");
        });

        modelBuilder.Entity<HistoriaClinica>(entity =>
        {
            entity.HasKey(e => e.IdHistoriaClinica).HasName("PK__Historia__F44FD72AD76AD411");

            entity.ToTable("Historia_Clinica");

            entity.Property(e => e.IdHistoriaClinica)
                .ValueGeneratedNever()
                .HasColumnName("IdHistoria_Clinica");

            entity.HasOne(d => d.MascotaNavigation).WithMany(p => p.HistoriaClinicas)
                .HasForeignKey(d => d.Mascota)
                .HasConstraintName("FK__Historia___Masco__5441852A");
        });

        modelBuilder.Entity<Mascotum>(entity =>
        {
            entity.HasKey(e => e.IdMascota).HasName("PK__Mascota__8E0681126E9FACC4");

            entity.Property(e => e.IdMascota)
                .ValueGeneratedNever()
                .HasColumnName("idMascota");
            entity.Property(e => e.Especie)
                .HasMaxLength(45)
                .IsUnicode(false);
            entity.Property(e => e.FechaNacimiento).HasColumnType("datetime");
            entity.Property(e => e.NombreMascota)
                .HasMaxLength(45)
                .IsUnicode(false);
            entity.Property(e => e.Raza)
                .HasMaxLength(45)
                .IsUnicode(false);

            entity.HasOne(d => d.DueñoNavigation).WithMany(p => p.Mascota)
                .HasForeignKey(d => d.Dueño)
                .HasConstraintName("FK__Mascota__Dueño__5165187F");
        });

        modelBuilder.Entity<Persona>(entity =>
        {
            entity.HasKey(e => e.DocPersona).HasName("PK__Persona__139D1D1F7DC03B88");

            entity.ToTable("Persona");

            entity.Property(e => e.DocPersona).ValueGeneratedNever();
            entity.Property(e => e.Apellidos)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Email)
                .HasMaxLength(45)
                .IsUnicode(false);
            entity.Property(e => e.Nombres)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Password)
                .HasMaxLength(45)
                .IsUnicode(false);
            entity.Property(e => e.Telefono)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.TipoDoc)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Usuario)
                .HasMaxLength(45)
                .IsUnicode(false);

            entity.HasMany(d => d.RolIdRols).WithMany(p => p.PersonasDocPersonas)
                .UsingEntity<Dictionary<string, object>>(
                    "PersonaRol",
                    r => r.HasOne<Rol>().WithMany()
                        .HasForeignKey("RolIdRol")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__Persona_R__Rol_i__4E88ABD4"),
                    l => l.HasOne<Persona>().WithMany()
                        .HasForeignKey("PersonasDocPersona")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__Persona_R__Perso__4D94879B"),
                    j =>
                    {
                        j.HasKey("PersonasDocPersona", "RolIdRol").HasName("PK__Persona___3C89C931E65E4415");
                        j.ToTable("Persona_Rol");
                        j.IndexerProperty<int>("PersonasDocPersona").HasColumnName("Personas_DocPersona");
                        j.IndexerProperty<int>("RolIdRol").HasColumnName("Rol_idRol");
                    });
        });

        modelBuilder.Entity<Rol>(entity =>
        {
            entity.HasKey(e => e.IdRol).HasName("PK__Rol__3C872F76F57DAF5A");

            entity.ToTable("Rol");

            entity.Property(e => e.IdRol)
                .ValueGeneratedNever()
                .HasColumnName("idRol");
            entity.Property(e => e.NombreRol)
                .HasMaxLength(45)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
