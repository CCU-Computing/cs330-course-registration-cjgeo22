using System;
using System.Collections.Generic;

namespace cs330_proj1;

public class CourseRepository 
{
    public List<Course> Courses { get; set; } = [];
    public List<CoreGoal> Goals { get; set; } = [];
    public List<CourseOffering> Offerings { get; set; } = [];

    //Add more data as needed 
    public CourseRepository() 
    {
        Course c1 = new() { Name="ARTD 201", Title="graphic design", Credits=3.0, Description="graphic design descr" };
        Course c2 = new() { Name="ARTS 101", Title="art studio", Credits=3.0, Description="studio descr" };
        Course c3 = new() { Name="STAT 201", Title="stats", Credits=4.0, Description="stats descr" };
        Course c4 = new() { Name="ENGL 302", Title="Math as a Communication language", Credits=4.0, Description="communication descr" };
        
        Courses.AddRange([c1, c2, c3, c4]);

        CourseOffering co1 = new() { TheCourse=c1, Section="D1", Semester="Spring 2021" };
        CourseOffering co2 = new() { TheCourse=c3, Section="01", Semester="Spring 2021" };
        CourseOffering co3 = new() { TheCourse=c2, Section="01", Semester="Spring 2022" };
        
        Offerings.AddRange([co1, co2, co3]);

        CoreGoal cg1 = new() { Id="CG1", Name="Artistic Expression", Description="Desc for artistic expression", Courses = [c1, c2] };
        CoreGoal cg2 = new() { Id="CG2", Name="Quantitative Literacy", Description="Desc for quantitative literacy", Courses = [c2, c3] };
        CoreGoal cg3 = new() { Id="CG3", Name="Effective Communication", Description="Desc for communication", Courses = [c4, c3] };
        
        Goals.AddRange([cg1, cg2, cg3]);
    }//end constructor

    public List<CourseOffering> getOfferingsByGoalIdAndSemester(string theGoalId, string semester) 
    {
        CoreGoal? theGoal=null;
        foreach(CoreGoal cg in Goals) 
        {
            if(cg.Id.Equals(theGoalId)) 
            {
                theGoal=cg; break;
            }
        }
        
        if(theGoal==null) throw new Exception("Didn't find the goal");
        
        //search list of courses, then for each course, search offerings
        List<CourseOffering> courseOfferingsThatMeetGoal = [];
        
        foreach(CourseOffering c in Offerings) 
        {
            if(c.Semester.Equals(semester) && theGoal.Courses.Contains(c.TheCourse)) 
            {
                courseOfferingsThatMeetGoal.Add(c);
            }
        }//end for
        
        return courseOfferingsThatMeetGoal;
    }
}