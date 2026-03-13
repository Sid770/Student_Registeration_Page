using Microsoft.EntityFrameworkCore;
using StudentRegister.Api.Models;

namespace StudentRegister.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<StudentRegistration> StudentRegistrations => Set<StudentRegistration>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>()
            .HasIndex(x => x.Username)
            .IsUnique();

        modelBuilder.Entity<StudentRegistration>()
            .HasIndex(x => x.Email)
            .IsUnique();
    }
}
