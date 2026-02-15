using System;

namespace cs330_proj1;

public class CourseOffering : IComparable<CourseOffering>
{
    public Course TheCourse { get; set; } = null!;
    public string Semester { get; set; } = string.Empty;
    public string Section { get; set; } = string.Empty;
    // public string Instructor {get;set;}

    public override string ToString() 
    {
        return $"{TheCourse} Section {Section} offered ({Semester})\n";
    }

    public int CompareTo(CourseOffering? other) 
    {
        if (other == null) return 1;
        return string.Compare(this.Semester, other.Semester, StringComparison.Ordinal);
    }
}