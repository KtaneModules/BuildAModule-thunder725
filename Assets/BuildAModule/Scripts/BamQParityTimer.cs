using UnityEngine;

public class BamQParityTimer : BamQuirk {

    [SerializeField] GameObject timerMesh;
    int allowedParity;

    public override void HideSelf()
    {
        timerMesh.SetActive(false);
    }

    public override KMSelectable[] InitializeMechanism()
    {
        timerMesh.SetActive(true);

        allowedParity = BamExtensions.CharToInt(moduleScriptReference.serialNumber[5]) % 2;

        MechanismLog(true, "Initialization Complete. Submissions are allowed on {0} seconds.", allowedParity == 0 ? "even" : "odd");
        return new KMSelectable[0];
    }

    public override bool ModuleReceivedDigit()
    {
        int currentSubmissionTime = Mathf.FloorToInt(moduleScriptReference.bombInfo.GetTime());
        if (currentSubmissionTime % 2 == allowedParity)
        {
            MechanismLog(true, "Submitted a digit on an {0} second. That is correct", allowedParity == 0 ? "even" : "odd");
            return true;
        }
        else
        {
            MechanismLog(true, "Submitted a digit on an {0} second. That is incorrect, module will strike and submission has been ignored.", allowedParity == 1 ? "even" : "odd");
            return false;
        }
    }
}
