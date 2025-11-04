namespace WebApplication1;

using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<VacancyStats> VacancyStats { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<VacancyStats>()
            .HasKey(v => v.Id);

        modelBuilder.Entity<VacancyStats>()
            .Property(v => v.Date)
            .HasColumnType("date");
    }
}
