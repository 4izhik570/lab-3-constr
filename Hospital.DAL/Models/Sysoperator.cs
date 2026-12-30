using System;
using System.Collections.Generic;

namespace Hospital.DAL.Models;

public partial class Sysoperator
{
    public int Id { get; set; }

    public int Sysuserid { get; set; }

    public virtual Sysuser Sysuser { get; set; } = null!;
}
