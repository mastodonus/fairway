namespace Fairway.Domain.Course;

public interface ICourseRepository
{
    Task<Course?> GetOne(Guid id);
    Task<List<Course>> GetMany();
    Task Update(Course course);
    Task Create(Course course);
    Task Delete(Guid id);
}