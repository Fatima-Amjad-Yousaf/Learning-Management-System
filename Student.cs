using System;
using System.Collections.Generic;

namespace AMS.Models;

public partial class Student
{
    public int StudentId { get; set; }

    public int? UserId { get; set; }

    public string? RegistrationNo { get; set; }

    public string? FullName { get; set; }

    public bool? IsActive { get; set; }

    public string RollNo { get; set; } = null!;

    public virtual ICollection<AssignStudent> AssignStudents { get; set; } = new List<AssignStudent>();

    public virtual ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();

    public virtual ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();

    public virtual ICollection<StudentCourse> StudentCourses { get; set; } = new List<StudentCourse>();

    public virtual ICollection<StudentSection> StudentSections { get; set; } = new List<StudentSection>();

    public virtual User? User { get; set; }
}
