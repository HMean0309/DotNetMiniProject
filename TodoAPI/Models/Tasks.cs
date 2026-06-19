using System;
using System.Collections.Generic;

namespace TodoAPI.Models;

public partial class Tasks
{
    public int TaskId { get; set; }

    public string Title { get; set; } = null!;

    public bool? IsCompleted { get; set; }

    public int? UserId { get; set; }

    public virtual Users? User { get; set; }
}
