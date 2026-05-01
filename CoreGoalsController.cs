using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace cs330_proj1;

[ApiController]
[Route("[controller]")]
public class CoreGoalsController : ControllerBase
{
    private readonly CourseServices _service;

    public CoreGoalsController(CourseServices service)
    {
        _service = service;
    }

    [HttpGet]
    public ActionResult<IEnumerable<CoreGoal>> GetAllCoreGoals()
    {
        return Ok(_service.GetAllCoreGoals());
    }

    [HttpGet("{id}")]
    public ActionResult<CoreGoal> GetCoreGoal(string id, [FromQuery] bool includeCourses = false)
    {
        if (includeCourses)
        {
             return Ok(_service.GetCoreGoalWithCoursesById(id));
        }
        return Ok(_service.GetCoreGoalById(id)); 
    }

    [HttpGet("{id}/courses")]
    public ActionResult<IEnumerable<Course>> GetCoursesForGoal(string id)
    {
        return Ok(_service.GetCoursesForCoreGoalById(id));
    }

    [HttpPost]
    public ActionResult<CoreGoal> CreateCoreGoal([FromBody] CoreGoal goal)
    {
        var created = _service.InsertCoreGoal(goal);
        return Created($"/coregoals/{created.Id}", created);
    }

    [HttpPut("{id}")]
    public ActionResult UpdateCoreGoal(string id, [FromBody] CoreGoal goal)
    {
        _service.UpdateCoreGoal(id, goal);
        return NoContent();
    }

    [HttpPut("{id}/courses")]
    public ActionResult AddCourseToGoal(string id, [FromBody] Course course)
    {
        _service.AddCourseToCoreGoal(id, course);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public ActionResult DeleteCoreGoal(string id)
    {
        _service.DeleteCoreGoal(id);
        return NoContent();
    }
}