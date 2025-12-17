namespace Fairway.Domain.Course;

public interface ICourseRepository
{
    Task<Course?> GetOne(Guid id);
    Task<List<Course>> GetMany();
    Task UpdateAsync(Course course);
    Task Create(Course course);
    Task DeleteAsync(Guid id);
}