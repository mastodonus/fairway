using Fairway.Domain.Course;
using Fairway.Infrastructure.Extensions;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Fairway.Infrastructure.Repositories;

public class CourseRepository : ICourseRepository
{
    /// TODO: Replace sql statements with procedures
    
    private readonly IDatabaseContext _dbContext;
    public CourseRepository(IDatabaseContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Course?> GetOne(Guid id)
    {
        const string sql = "select * from courses where course_id = @id";
        await using var reader = await _dbContext.ExecuteQuery(sql, new Dictionary<string, object> { { "@course_id", id } });
        return await reader.ReadAsync()
            ? MapToCourse(reader)
            : null;
    }

    public async Task<List<Course>> GetMany()
    {
        var results = new List<Course>();

        const string sql = "select * from courses where course_id = @id";
        await using var reader = await _dbContext.ExecuteQuery(sql, new Dictionary<string, object>());
        while (await reader.ReadAsync())
        {
            results.Add(MapToCourse(reader)); 
        }

        return results;
    }

    public Task Update(Course course)
    {
        const string sql = "update courses set name = @name where course_id = @id";
        return _dbContext.ExecuteNonQuery(sql, new Dictionary<string, object>
        {
            { "@course_id", course.Id },
            { "@name", course.Name },
        });
    }

    public Task Create(Course course)
    {
        const string sql = "insert into courses (name) values (@name);";
        return _dbContext.ExecuteNonQuery(sql, new Dictionary<string, object>
        {
            { "@name", course.Name },
        });
    }

    public Task Delete(Guid id)
    {
        const string sql = "delete from courses where course_id = @id";
        return _dbContext.ExecuteNonQuery(sql, new Dictionary<string, object>
        {
            { "@course_id", id },
        });
    }

    private Course MapToCourse(NpgsqlDataReader reader)
    {
        return new Course
        {
            Id = reader.GetSafeGuid("course_id"),
            Name = reader.GetSafeString("name"),
        };
    }
}