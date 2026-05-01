using System;

namespace cs330_proj1;

public class CourseOffering : IComparable<CourseOffering>
{
    // Adding = new() prevents null reference warnings in modern .NET
    public Course TheCourse { get; set; } = new(); 
    public string Semester { get; set; } = string.Empty;
    public string Section { get; set; } = string.Empty;

    public override string ToString() 
    {
        return $"{TheCourse.Name} Section {Section} offered ({Semester})\n";
    }

    public int CompareTo(CourseOffering? other) 
    {
        if (other == null) return 1;
        return string.Compare(this.Semester, other.Semester, StringComparison.OrdinalIgnoreCase);
    }
}