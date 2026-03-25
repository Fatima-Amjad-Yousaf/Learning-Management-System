using System;
using System.Collections.Generic;

namespace AMS.Models;

public partial class Course
{
    public int CourseId { get; set; }

    public string? CourseCode { get; set; }

    public string? CourseName { get; set; }

    public virtual ICollection<AssignStudent> AssignStudents { get; set; } = new List<AssignStudent>();

    public virtual ICollection<AssignTeacher> AssignTeachers { get; set; } = new List<AssignTeacher>();

    public virtual ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();

    public virtual ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();

    public virtual ICollection<StudentCourse> StudentCourses { get; set; } = new List<StudentCourse>();

    public virtual ICollection<TeacherCourse> TeacherCourses { get; set; } = new List<TeacherCourse>();
}
