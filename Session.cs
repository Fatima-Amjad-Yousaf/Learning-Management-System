using System;
using System.Collections.Generic;

namespace AMS.Models;

public partial class Session
{
    public int SessionId { get; set; }

    public string SessionName { get; set; } = null!;

    public virtual ICollection<Section> Sections { get; set; } = new List<Section>();
}
