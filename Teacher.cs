using System;
using System.Collections.Generic;

namespace AMS.Models;

public partial class Teacher
{
    public int TeacherId { get; set; }

    public int? UserId { get; set; }

    public string? FullName { get; set; }

    public string Email { get; set; } = null!;

    public bool? IsActive { get; set; }

    public virtual ICollection<AssignTeacher> AssignTeachers { get; set; } = new List<AssignTeacher>();

    public virtual ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();

    public virtual ICollection<TeacherCourse> TeacherCourses { get; set; } = new List<TeacherCourse>();

    public virtual User? User { get; set; }
}
