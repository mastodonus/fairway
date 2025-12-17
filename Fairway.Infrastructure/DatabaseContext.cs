using Fairway.Domain.Course;
using Microsoft.EntityFrameworkCore;

namespace Fairway.Infrastructure;

public class DatabaseContext : DbContext
{
    public DatabaseContext(DbContextOptions<DatabaseContext> options)
        : base(options)
    { }

    public DbSet<Course> Courses => Set<Course>();
}