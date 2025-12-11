using Microsoft.EntityFrameworkCore;
using ZapatosApp.Models;

namespace ZapatosApp.Data;

public class ZapatosContext : DbContext
{
    public ZapatosContext(DbContextOptions<ZapatosContext> options) : base(options) { }

    public DbSet<Zapato> Zapatos { get; set; }
    public DbSet<Categoria> Categorias { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Categoria>().HasIndex(c => c.Nombre).IsUnique(false);
        modelBuilder.Entity<Zapato>()
            .HasOne(z => z.Categoria)
            .WithMany(c => c.Zapatos)
            .HasForeignKey(z => z.CategoriaId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
