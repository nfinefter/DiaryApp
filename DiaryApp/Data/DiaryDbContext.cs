using Microsoft.EntityFrameworkCore;

public class DiaryDbContext : DbContext
{
    public DiaryDbContext(DbContextOptions<DiaryDbContext> options) : base(options) { }

    public DbSet<DiaryEntry> Entries => Set<DiaryEntry>();
}