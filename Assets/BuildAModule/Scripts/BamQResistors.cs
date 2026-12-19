using UnityEngine;

public class BamQResistors : BamQuirk {

	[SerializeField] GameObject allResistorsContainer;


    public override void HideSelf()
    {
        allResistorsContainer.SetActive(false);
    }


    public override KMSelectable[] InitializeMechanism()
    {
        allResistorsContainer.SetActive(true);

        moduleScriptReference.resistorsPresent = true;

        MechanismLog(true, "Initialization Complete");
        return new KMSelectable[0];
    }
}
