using System;
using System.Collections.Generic;

namespace AMS.Models;

public partial class Section
{
    public int SectionId { get; set; }

    public string? SectionName { get; set; }

    public int? SessionId { get; set; }

    public virtual Session? Session { get; set; }

    public virtual ICollection<StudentSection> StudentSections { get; set; } = new List<StudentSection>();
}
