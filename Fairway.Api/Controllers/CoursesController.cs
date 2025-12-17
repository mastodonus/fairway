using Fairway.Domain.Course;
using Microsoft.AspNetCore.Mvc;

namespace Fairway.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class CoursesController : ControllerBase
{
    private readonly ICourseRepository _courseRepository;
    public CoursesController(ICourseRepository courseRepository)
    {
        _courseRepository = courseRepository;
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetOne([FromRoute] Guid id)
    {
        var club = await _courseRepository.GetOne(id);
        if (club is null)
        {
            return NotFound($"Course with id {id} does not exist.");
        }
        
        return Ok(club);
    }
    
    [HttpGet]
    public async Task<IEnumerable<Course>> GetMany()
    {
        return await _courseRepository.GetMany();
    }

    public async Task<IActionResult> CreateOne(Course course)
    {
        await _courseRepository.Create(course);
        var club = await _courseRepository.GetOne(id);
    }
}