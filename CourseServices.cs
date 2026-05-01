using System.Collections.Generic;

namespace cs330_proj1;
public class CourseServices
{
    private readonly ICourseRepository _repo;

    public CourseServices(ICourseRepository repo)
    {
        _repo = repo;
    }

    public bool UpdateCourseByName(string name, Course modifiedCourse) => _repo.UpdateCourseByName(name, modifiedCourse);
    public bool DeleteCourseByName(string name) => _repo.DeleteCourseByName(name);

    public IEnumerable<CoreGoal> GetAllCoreGoals() => _repo.GetAllCoreGoals();
    public CoreGoal GetCoreGoalById(string id) => _repo.GetCoreGoalById(id);
    public CoreGoal GetCoreGoalWithCoursesById(string id) => _repo.GetCoreGoalWithCoursesById(id);
    public IEnumerable<Course> GetCoursesForCoreGoalById(string id) => _repo.GetCoursesForCoreGoalById(id);
    public CoreGoal InsertCoreGoal(CoreGoal newGoal) => _repo.InsertCoreGoal(newGoal);
    public bool UpdateCoreGoal(string id, CoreGoal modifiedGoal) => _repo.UpdateCoreGoal(id, modifiedGoal);
    public bool AddCourseToCoreGoal(string id, Course newCourse) => _repo.AddCourseToCoreGoal(id, newCourse);
    public bool DeleteCoreGoal(string id) => _repo.DeleteCoreGoal(id);
}