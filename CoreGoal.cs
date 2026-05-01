using System;
using System.Collections.Generic;
using System.Text;

namespace cs330_proj1;

public class CoreGoal : IComparable<CoreGoal>
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    
    // Modern .NET 10 empty collection initialization
    public List<Course> Courses { get; set; } = []; 

    public override string ToString() 
    {
        // Target-typed new()
        StringBuilder courseList = new(); 
        foreach(Course c in Courses) 
        {
            courseList.Append(c.ToString() + ",");
        }
        return $"{Id}-{Name}: {Description} ()\n{courseList}\n";
    }

    public int CompareTo(CoreGoal? other) 
    {
        if (other == null) return 1;
        return string.Compare(this.Name, other.Name, StringComparison.OrdinalIgnoreCase);
    }
}