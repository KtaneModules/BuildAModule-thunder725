#pragma warning disable IDE0044
using UnityEngine;

public class BamQMassiveWires : BamQuirk {

    [SerializeField] GameObject objectToHide;
    [SerializeField] MeshRenderer[] allWires;
    [SerializeField] Material[] possibleWireMaterials;

    public override void HideSelf()
    {
        objectToHide.SetActive(false);
    }

    public override KMSelectable[] InitializeMechanism()
    {
        objectToHide.SetActive(true);

        foreach (MeshRenderer r in allWires)
        {
            r.material = possibleWireMaterials.PickRandom();
        }

        moduleScriptReference.massiveWiresPresent = true;

        MechanismLog(true, "Initialization Complete");
        return new KMSelectable[0];
    }
}
