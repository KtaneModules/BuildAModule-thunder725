#pragma warning disable IDE0044
using UnityEngine;

public class BamIBigButton : BamInput {


    [SerializeField] GameObject bigButtonObject, counterObject, submitButtonObject;
    [SerializeField] KMSelectable bigButtonSelectable, submitButtonSelectable;
    [SerializeField] TextMesh counterText;

    int currentValue;

    public override void HideSelf()
    {
        bigButtonObject.SetActive(false);
        counterObject.SetActive(false);
        submitButtonObject.SetActive(false);
        counterText.gameObject.SetActive(false);
    }

    public override KMSelectable[] InitializeMechanism()
    {
        bigButtonObject.SetActive(true);
        counterObject.SetActive(true);
        submitButtonObject.SetActive(true);
        counterText.gameObject.SetActive(true);

        bigButtonSelectable.OnInteract += BigButtonGetsPressed;
        submitButtonSelectable.OnInteract += SubmitButtonGetsPressed;

        currentValue = 0;
        UpdateCounterText();

        MechanismLog(true, "Initialization Complete");

        return new KMSelectable[2] { bigButtonSelectable, submitButtonSelectable };
    }

    bool BigButtonGetsPressed()
    {
        // Visual and Sound feedback
        bigButtonSelectable.AddInteractionPunch(1f);
        moduleScriptReference.PlayBigButtonSound();

        StartButtonInteractionFeedback(bigButtonSelectable.transform, Axis.Y, 0.005f, 0.013f, 0.2f);

        currentValue = (currentValue + 1) % 10;
        UpdateCounterText();

        return false;
    }

    bool SubmitButtonGetsPressed()
    {
        // Visual and Sound feedback
        submitButtonSelectable.AddInteractionPunch(1f);
        moduleScriptReference.PlayBigButtonSound();

        StartButtonInteractionFeedback(submitButtonSelectable.transform, Axis.Y, 0.005f, 0.013f, 0.2f);

        if (moduleScriptReference.moduleSolved)
        { return false; }

        moduleScriptReference.ReceiveDigitFromInput(currentValue);

        return false;
    }

    void UpdateCounterText()
    {
        counterText.text = currentValue.ToString();
    }
}
