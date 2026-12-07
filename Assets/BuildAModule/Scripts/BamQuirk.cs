using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BamQuirk : BamMechanism
{
    public override void HideSelf()
    {

    }

    public override KMSelectable[] InitializeMechanism()
    {
        return null;
    }

    /// <summary>
    /// Returns TRUE if the digit should be taken into account, FALSE otherwise
    /// False will also return a Stike.
    /// </summary>
    public virtual bool ModuleReceivedDigit()
    { return true; }
}
