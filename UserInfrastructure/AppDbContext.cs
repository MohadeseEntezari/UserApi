using Microsoft.EntityFrameworkCore;
using UserDomain;

namespace UserInfrastructure;

public class AppDbContext : DbContext
{

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(b =>
        {
            b.HasKey(u => u.Id);
            b.Property(u => u.FirstName).IsRequired().HasMaxLength(200);
            b.Property(u => u.LastName).IsRequired().HasMaxLength(200);
            b.Property(u => u.Email).IsRequired().HasMaxLength(320);
            b.Property(u => u.CreatedAt).IsRequired();
        });
    }
    public DbSet<User> Users { get; set; }
}
