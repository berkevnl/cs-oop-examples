using DDD.Models;
using Microsoft.EntityFrameworkCore;

namespace DDD.Repositories;

class RepositoryContext : DbContext // veri tabanıyla ilgili her şey DbContext ile ilgili
{
    public DbSet<Student> Students { get; set; } // tablolar DbSet'e karşılık gelir
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
        optionsBuilder.UseSqlite("Data Source = app.db;");
    }
}