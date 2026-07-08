using Microsoft.EntityFrameworkCore;
using StudnetTracker.Models;

namespace StudentTracker.Data;

public class StudentTrackerContext : DbContext
{
    public DbSet<Assignment> Assignments => Set<Assignment>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=studenttracker.db");
    }
}
