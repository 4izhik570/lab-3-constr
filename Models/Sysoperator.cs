using System;
using System.Collections.Generic;

namespace Lab3_Layers.Models;

public partial class Sysoperator
{
    public int Id { get; set; }

    public int Sysuserid { get; set; }

    public virtual Sysuser Sysuser { get; set; } = null!;
}
