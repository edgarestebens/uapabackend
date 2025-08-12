using Microsoft.EntityFrameworkCore;
using uapabackend.Entidades;

namespace uapabackend.Datos
{
    public class ApplicationDbContext: DbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

           
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Tdominio>()
                .HasKey(d => d.DOMI_CODIGO);

            modelBuilder.Entity<TtipoDominio>()
                .HasKey(t => t.TIDO_CODIGO);

            modelBuilder.Entity<Tlugar>()
                .HasKey(l => l.LUGA_CODIGO);

            modelBuilder.Entity<Tdominio>()
                .Property(d => d.DOMI_CODIGO)
                .ValueGeneratedNever();

            modelBuilder.Entity<TtipoDominio>()
                .Property(t => t.TIDO_CODIGO)
                .ValueGeneratedNever();

            modelBuilder.Entity<Tlugar>()
                .Property(l => l.LUGA_CODIGO)
                .ValueGeneratedNever();

            modelBuilder.Entity<Tdominio>()
                .HasOne(d => d.TipoDominio)
                .WithMany(t => t.Dominios)
                .HasForeignKey(d => d.DOMI_TIPO_DOMINIO)
                .HasConstraintName("FK_TDOMINIO_TTIPO_DOMINIO");

            modelBuilder.Entity<Tlugar>()
                .HasOne(l => l.Dominio)
                .WithMany(d => d.Lugares)
                .HasForeignKey(l => l.LUGA_CODIGO_LISTA)
                .HasConstraintName("FK_TLUGAR_TDOMINIO");

            modelBuilder.Entity<Tlugar>()
                .HasOne(l => l.LugarPadre)
                .WithMany(lp => lp.LugaresHijos)
                .HasForeignKey(l => l.LUGA_DEPENDE)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_TLUGAR_TLUGAR");


            //ingreso de datos a las tablas
            modelBuilder.Entity<TtipoDominio>().HasData(
                new TtipoDominio
                {
                    TIDO_CODIGO = 1,
                    TIDO_NOMBRE = "LUGARES",
                    TIDO_DESCRIPCION = "Tipo de dominio para lugares",
                    TIDO_ESTADO = true
                }
            );

            modelBuilder.Entity<Tdominio>().HasData(
                new Tdominio
                {
                    DOMI_CODIGO = 1,
                    DOMI_CODIGO_LISTA = 1,
                    DOMI_ABREVIATURA = "DEPTO",
                    DOMI_DESCRIPCION = "DEPARTAMENTO",
                    DOMI_TIPO_DOMINIO = 1,
                    DOMI_ESTADO = true
                },
                new Tdominio
                {
                    DOMI_CODIGO = 2,
                    DOMI_CODIGO_LISTA = 2,
                    DOMI_ABREVIATURA = "MUNIC",
                    DOMI_DESCRIPCION = "MUNICIPIO",
                    DOMI_TIPO_DOMINIO = 1,
                    DOMI_ESTADO = true
                }
            );

        }


        public DbSet<Tdominio> PFT_TDOMINIO { get; set; }
        public DbSet<TtipoDominio> PFT_TTIPO_DOMINIO { get; set; }
        public DbSet<Tlugar> PFT_TLUGAR { get; set; }


    }
}
