using Fairway.Domain.Course;
using Microsoft.EntityFrameworkCore;

namespace Fairway.Infrastructure.Repositories;

public class CourseRepository : ICourseRepository
{
    private readonly DatabaseContext _dbContext;
    public CourseRepository(DatabaseContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Course?> GetOne(Guid id)
    {
        return await _dbContext.Courses.FindAsync(id);
    }

    public Task<List<Course>> GetMany()
    {
        return _dbContext.Courses.AsNoTracking().ToListAsync();
    }

    public async Task UpdateAsync(Course course)
    {
        _dbContext.Courses.Update(course);
        await _dbContext.SaveChangesAsync();
    }

    public async Task Create(Course course)
    {
        _dbContext.Courses.Add(course);
        await _dbContext.SaveChangesAsync();
    }
    public async Task DeleteAsync(Guid id)
    {
        var Course = await _dbContext.Courses.FindAsync(id);
        if (Course is null)
        {
            return;
        }

        _dbContext.Courses.Remove(Course);
        await _dbContext.SaveChangesAsync();
    }
}