using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BamQBlackHoleBomb : BamQuirk {

    [SerializeField] GameObject[] Meshes;

    public override void HideSelf()
    {
        foreach(GameObject go in Meshes)
        {
            go.SetActive(false);
        }
    }

    public override KMSelectable[] InitializeMechanism()
    {
        foreach (GameObject go in Meshes)
        {
            go.SetActive(true);
        }

        moduleScriptReference.blackHoleBombPresent = true;

        MechanismLog(true, "Initialization Complete. Be careful.");
        return new KMSelectable[0];
    }

}
