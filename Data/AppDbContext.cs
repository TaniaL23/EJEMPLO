using Microsoft.EntityFrameworkCore;
using AdopcionWeb.Models;

namespace AdopcionWeb.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Pet> Pets => Set<Pet>();
    public DbSet<Adopter> Adopters => Set<Adopter>();
    public DbSet<Adoption> Adoptions => Set<Adoption>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        base.OnModelCreating(mb);

        // Pet
        mb.Entity<Pet>()
          .Property(p => p.Name).IsRequired();
        mb.Entity<Pet>()
          .Property(p => p.Type).IsRequired();
        mb.Entity<Pet>()
          .Property(p => p.AdoptionStatus).HasMaxLength(20);

        // Adopter
        mb.Entity<Adopter>()
          .Property(a => a.FullName).IsRequired();
        mb.Entity<Adopter>()
          .Property(a => a.Email).IsRequired();

        // Adoption: PetId UNIQUE => una mascota solo puede tener 1 adopción
        mb.Entity<Adoption>()
          .HasIndex(a => a.PetId)
          .IsUnique();

        mb.Entity<Adoption>()
          .HasOne(a => a.Pet)
          .WithOne(p => p.Adoption)
          .HasForeignKey<Adoption>(a => a.PetId)
          .OnDelete(DeleteBehavior.Restrict);

        mb.Entity<Adoption>()
          .HasOne(a => a.Adopter)
          .WithMany(d => d.Adoptions)
          .HasForeignKey(a => a.AdopterId)
          .OnDelete(DeleteBehavior.Restrict);
    }
}
