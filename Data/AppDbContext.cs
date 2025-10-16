using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using SisremaPrueba.Models;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace SistemaEmpresarial.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Alumno> Alumnos => Set<Alumno>();
        public DbSet<Sexo> Genero=> Set<Sexo>();

        public DbSet<Matricula> Matriculas => Set<Matricula>();
        public DbSet<Periodo> Periodos => Set<Periodo>();
        public DbSet<Grado> Grados => Set<Grado>();
        public DbSet<Seccion> Secciones => Set<Seccion>();



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            var charToString = new ValueConverter<char, string>(v => v.ToString(), v => string.IsNullOrEmpty(v) ? ' ' : v[0]);

            // Alumno con FKs

            modelBuilder.Entity<Alumno>(e =>
            {
                e.ToTable("Alumno");
                e.HasKey(c => c.IIDALUMNO);
                e.Property(c => c.NOMBRE).HasMaxLength(50).IsRequired();
                e.Property(c => c.APPATERNO).HasMaxLength(50).IsRequired();
                e.Property(c => c.APMATERNO).HasMaxLength(50).IsRequired();
                e.Property(c => c.FECHANACIMIENTO).HasColumnType("datetime");
                e.Property(c => c.IIDSEXO);
                e.Property(c => c.TELEFONO).HasMaxLength(15);
                e.Property(c => c.BHABILITADO).HasConversion<int>().HasColumnType("int"); ;

                e.HasOne(p => p.SEXO)
                    .WithMany()
                    .HasForeignKey(p => p.IIDSEXO)
                    .OnDelete(DeleteBehavior.Restrict);



            });
            modelBuilder.Entity<Sexo>(e =>
            {
                e.ToTable("Sexo");
                e.HasKey(x => x.IIDSEXO);
                e.Property(x => x.NOMBRE).IsRequired().HasMaxLength(50).IsUnicode(false).HasColumnType("varchar(50)");
                e.HasData(
                    new Sexo { IIDSEXO = 1, NOMBRE = "MASCULINO M" },
                    new Sexo { IIDSEXO = 2, NOMBRE = "FEMENINO F" }
                     );
            });

            modelBuilder.Entity<Matricula>(e =>
            {
                e.ToTable("Matricula");
                e.HasKey(c => c.IDMATRICULA);
                e.Property(c => c.FECHAINICIO).HasColumnType("datetime"); 
                e.Property(c => c.FECHAFIN).HasColumnType("datetime");

                e.HasOne(p => p.PERIODO)
                 .WithMany()
                 .HasForeignKey(p => p.IDPERIODO)
                 .OnDelete(DeleteBehavior.Restrict);

                      e.HasOne(p => p.GRADO)
                    .WithMany()
                    .HasForeignKey(p => p.IDGRADO)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(p => p.SECCION)
                  .WithMany()
                  .HasForeignKey(p => p.IDSECCION)
                  .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(p => p.ALUMNO)
                  .WithMany()
                  .HasForeignKey(p => p.IIDALUMNO)
                  .OnDelete(DeleteBehavior.Restrict);


            });

            modelBuilder.Entity<Periodo>(e=>
            {
                e.ToTable("Periodo");
                e.HasKey(c => c.IDPERIODO);
                e.Property(c => c.NOMBRE).HasMaxLength(50).IsUnicode(false).HasColumnType("varchar(50)");
                e.HasData(
                  new Periodo { IDPERIODO = 1, NOMBRE = "2025" },
                  new Periodo { IDPERIODO = 2, NOMBRE = "2026" },
                  new Periodo { IDPERIODO = 3, NOMBRE = "2027" }
              );
                
               
            });

            modelBuilder.Entity<Grado>(e =>
            {
                e.ToTable("Grado");
                e.HasKey(c => c.IDGRADO);
                e.Property(c => c.NOMBRE).HasMaxLength(50).IsUnicode(false).HasColumnType("varchar(50)");
                e.HasData(
                  new Grado { IDGRADO = 1, NOMBRE = "PRIMERO" },
                  new Grado { IDGRADO = 2, NOMBRE = "SEGUNDO" },
                  new Grado { IDGRADO = 3, NOMBRE = "TERCERO" }
              );

            });

            modelBuilder.Entity<Seccion>(e =>
            {
                e.ToTable("Seccion");
                e.HasKey(c => c.IDSECCION);
                e.Property(c => c.NOMBRE).HasMaxLength(50).IsUnicode(false).HasColumnType("varchar(50)");
                e.HasData(
                  new Seccion { IDSECCION = 1, NOMBRE = "A" },
                  new Seccion { IDSECCION = 2, NOMBRE = "B" },
                  new Seccion { IDSECCION = 3, NOMBRE = "C" }
              );
            });
        }
    }
}
