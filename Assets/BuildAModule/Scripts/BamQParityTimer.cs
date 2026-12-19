#pragma warning disable IDE0044
using UnityEngine;

public class BamQParityTimer : BamQuirk {

    [SerializeField] GameObject timerMesh;

    public override void HideSelf()
    {
        timerMesh.SetActive(false);
    }

    public override KMSelectable[] InitializeMechanism()
    {
        timerMesh.SetActive(true);

        MechanismLog(true, "Initialization Complete. ");
        return new KMSelectable[0];
    }

    public override bool ModuleReceivedDigit(int digit)
    {
        int currentSubmissionTime = Mathf.FloorToInt(moduleScriptReference.bombInfo.GetTime());
        if (currentSubmissionTime % 2 == digit % 2)
        {
            MechanismLog(true, "Submitted a digit on an {0} second. That is correct", digit % 2 == 0 ? "even" : "odd");
            return true;
        }
        else
        {
            MechanismLog(true, "Submitted a digit on an {0} second. That is incorrect, module will strike and submission has been ignored.", digit % 2 == 1 ? "even" : "odd");
            return false;
        }
    }
}
