using System;
using System.Collections.Generic;

namespace AMS.Models;

public partial class StudentSection
{
    public int StudentSectionId { get; set; }

    public int? StudentId { get; set; }

    public int? SectionId { get; set; }

    public virtual Section? Section { get; set; }

    public virtual Student? Student { get; set; }
}
