using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IDropPowerup
{
    public Action<DropChance> dropTrigger { get; set; }
}
