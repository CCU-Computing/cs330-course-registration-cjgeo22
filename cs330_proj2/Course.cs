using System;

namespace cs330_proj1;

public class Course : IComparable<Course>
{
    public string Name { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public double Credits { get; set; }
    public string Description { get; set; } = string.Empty;

    public override string ToString() 
    {
        return $"{Name}: {Title} ({Credits})\n{Description}\n";
    }

    public int CompareTo(Course? other) 
    {
        if (other == null) return 1;
        return string.Compare(this.Name, other.Name, StringComparison.Ordinal);
    }
}