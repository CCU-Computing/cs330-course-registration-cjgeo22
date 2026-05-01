using MySql.Data.MySqlClient;
using System.Collections.Generic;

namespace cs330_proj1;
public class MySQLCourseRepository : ICourseRepository
{
    private readonly string _connectionString = "Server=localhost;User ID=root;Password=Jtwnnrb4!;Database=CourseInfo;";

    public bool UpdateCourseByName(string name, Course modifiedCourse)
    {
        using var connection = new MySqlConnection(_connectionString);
        connection.Open();
        using var command = new MySqlCommand("UPDATE Courses SET Name = @NewName WHERE Name = @OldName", connection);
        command.Parameters.AddWithValue("@NewName", modifiedCourse.Name);
        command.Parameters.AddWithValue("@OldName", name);
        return command.ExecuteNonQuery() > 0;
    }

    public bool DeleteCourseByName(string name)
    {
        using var connection = new MySqlConnection(_connectionString);
        connection.Open();
        using var command = new MySqlCommand("DELETE FROM Courses WHERE Name = @Name", connection);
        command.Parameters.AddWithValue("@Name", name);
        return command.ExecuteNonQuery() > 0;
    }

    public IEnumerable<CoreGoal> GetAllCoreGoals()
    {
        var goals = new List<CoreGoal>();
        using var connection = new MySqlConnection(_connectionString);
        connection.Open();
        using var command = new MySqlCommand("SELECT * FROM CoreGoals", connection);
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            // Now reading all three columns from the database
            goals.Add(new CoreGoal 
            { 
                Id = reader["Id"].ToString(),
                Name = reader["Name"].ToString(),
                Description = reader["Description"].ToString()
            });
        }
        return goals;
    }

    public CoreGoal GetCoreGoalById(string id)
    {
        using var connection = new MySqlConnection(_connectionString);
        connection.Open();
        using var command = new MySqlCommand("SELECT * FROM CoreGoals WHERE Id = @Id", connection);
        command.Parameters.AddWithValue("@Id", id);
        using var reader = command.ExecuteReader();
        if (reader.Read()) 
        {
            // Now reading all three columns from the database
            return new CoreGoal 
            { 
                Id = reader["Id"].ToString(),
                Name = reader["Name"].ToString(),
                Description = reader["Description"].ToString()
            };
        }
        return null;
    }

    public IEnumerable<Course> GetCoursesForCoreGoalById(string id)
    {
        var courses = new List<Course>();
        using var connection = new MySqlConnection(_connectionString);
        connection.Open();
        using var command = new MySqlCommand(@"
            SELECT c.* FROM Courses c 
            JOIN CoreGoalCourses cgc ON c.Id = cgc.CourseId 
            WHERE cgc.CoreGoalId = @Id", connection);
        command.Parameters.AddWithValue("@Id", id);
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            // Fully mapping the Course table so endpoint #7 works perfectly too!
            courses.Add(new Course 
            { 
                Id = reader["Id"].ToString(),
                Name = reader["Name"].ToString(),
                Title = reader["Title"].ToString(),
                Credits = Convert.ToDouble(reader["Credits"]),
                Description = reader["Description"].ToString()
            });
        }
        return courses;
    }

    public CoreGoal GetCoreGoalWithCoursesById(string id)
    {
        var goal = GetCoreGoalById(id);
        if (goal != null)
        {
            goal.Courses = (List<Course>)GetCoursesForCoreGoalById(id);
        }
        return goal;
    }

    public CoreGoal InsertCoreGoal(CoreGoal newGoal)
    {
        using var connection = new MySqlConnection(_connectionString);
        connection.Open();
        // Updated to include Name and Description
        using var command = new MySqlCommand("INSERT INTO CoreGoals (Id, Name, Description) VALUES (@Id, @Name, @Description)", connection);
        command.Parameters.AddWithValue("@Id", newGoal.Id);
        command.Parameters.AddWithValue("@Name", newGoal.Name);
        command.Parameters.AddWithValue("@Description", newGoal.Description);
        command.ExecuteNonQuery();
        return newGoal;
    }

    public bool UpdateCoreGoal(string id, CoreGoal modifiedGoal)
    {
        using var connection = new MySqlConnection(_connectionString);
        connection.Open();
        // Updated to change Name and Description where the ID matches
        using var command = new MySqlCommand("UPDATE CoreGoals SET Name = @Name, Description = @Description WHERE Id = @Id", connection);
        command.Parameters.AddWithValue("@Name", modifiedGoal.Name);
        command.Parameters.AddWithValue("@Description", modifiedGoal.Description);
        command.Parameters.AddWithValue("@Id", id);
        return command.ExecuteNonQuery() > 0;
    }

    public bool AddCourseToCoreGoal(string id, Course newCourse)
    {
        using var connection = new MySqlConnection(_connectionString);
        connection.Open();
        using var command = new MySqlCommand("INSERT INTO CoreGoalCourses (CoreGoalId, CourseId) VALUES (@GoalId, @CourseId)", connection);
        command.Parameters.AddWithValue("@GoalId", id);
        command.Parameters.AddWithValue("@CourseId", newCourse.Id); 
        return command.ExecuteNonQuery() > 0;
    }

    public bool DeleteCoreGoal(string id)
    {
        using var connection = new MySqlConnection(_connectionString);
        connection.Open();
        
        using var cmd1 = new MySqlCommand("DELETE FROM CoreGoalCourses WHERE CoreGoalId = @Id", connection);
        cmd1.Parameters.AddWithValue("@Id", id);
        cmd1.ExecuteNonQuery();

        using var cmd2 = new MySqlCommand("DELETE FROM CoreGoals WHERE Id = @Id", connection);
        cmd2.Parameters.AddWithValue("@Id", id);
        return cmd2.ExecuteNonQuery() > 0;
    }
}