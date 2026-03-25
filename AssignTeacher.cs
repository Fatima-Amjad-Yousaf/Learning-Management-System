using System;
using System.Collections.Generic;

namespace AMS.Models;

public partial class AssignTeacher
{
    public int AssignTeacherId { get; set; }

    public int TeacherId { get; set; }

    public int CourseId { get; set; }

    public virtual Course Course { get; set; } = null!;

    public virtual Teacher Teacher { get; set; } = null!;
}
