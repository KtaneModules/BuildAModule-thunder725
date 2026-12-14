using UnityEngine;

public class BamQRuleseedGen : BamQuirk {

    [SerializeField] GameObject chipGameObject;
    [SerializeField] TextMesh ruleseedText;
    int selectedRuleSeed;
    

    public override void HideSelf()
    {
        chipGameObject.SetActive(false);
        ruleseedText.gameObject.SetActive(false);
    }

    public override KMSelectable[] InitializeMechanism()
    {
        chipGameObject.SetActive(true);
        ruleseedText.gameObject.SetActive(true);

        selectedRuleSeed = UnityEngine.Random.Range(2, 10000);
        ruleseedText.text = selectedRuleSeed.ToString("0000"); // Show it with leading 0s until it's 4 digits long

        moduleScriptReference.overridenRuleSeed = new MonoRandom(selectedRuleSeed);

        MechanismLog(true, "Initialization Complete - Applying Rule Seed {0} instead of the Bomb's {1}",
            selectedRuleSeed, moduleScriptReference.ruleseedManager.GetRNG().Seed);
        return new KMSelectable[0];
    }
}
