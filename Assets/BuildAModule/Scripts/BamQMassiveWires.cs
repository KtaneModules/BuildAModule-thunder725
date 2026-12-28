#pragma warning disable IDE0044
using System.Collections.Generic;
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

        List<Material> _varietyMaterials = new List<Material>();
        for (int i = 0; i < 1 + allWires.Length / possibleWireMaterials.Length; i++)
        {
            _varietyMaterials.AddRange(possibleWireMaterials);
        }
        _varietyMaterials.Shuffle();

        for (int i = 0; i < allWires.Length; i ++)
        {
            allWires[i].material = _varietyMaterials[i];
        }

        moduleScriptReference.massiveWiresPresent = true;

        MechanismLog(true, "Initialization Complete");
        return new KMSelectable[0];
    }
}
