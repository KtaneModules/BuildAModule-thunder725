using HarmonyLib;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class BamILightsOut : BamInput
{

    /// <summary> All 16 possible buttons </summary>
    [SerializeField] KMSelectable[] allButtons;
    MeshRenderer[] buttonRenderers;
    [SerializeField] KMSelectable submitButton;
    [SerializeField] GameObject ButtonsParent, SubmitParent;

    bool[] enabledButtons;

    bool[] onButtons;

    [SerializeField] Material litLightMaterial, unlitLightMaterial;

    public override void HideSelf()
    {
        ButtonsParent.SetActive(false);
        SubmitParent.SetActive(false);
    }


    public override KMSelectable[] InitializeMechanism()
    {
        ButtonsParent.SetActive(true);
        SubmitParent.SetActive(true);

        buttonRenderers = new MeshRenderer[16];

        onButtons = new bool[16];

        submitButton.OnInteract += PressedSubmitButton;

        MechanismLog(true, "Initialization Semi-Complete, waiting for Rule Seed");
        // Return the Lights Out so their parenting can be properly done, and the Submit Button too!!
        return allButtons.AddItem(submitButton).ToArray();
    }

    // Initialization needs Rule Seed
    public override void RuleSeedGotSelected()
    {
        // Retrieve the allowed buttons from the Rule Seed
        enabledButtons = moduleScriptReference.lightsOutTable;

        for (int i = 0; i < 16; i++)
        {
            buttonRenderers[i] = allButtons[i].GetComponent<MeshRenderer>();

            if (enabledButtons[i])
            {
                int u = i;
                buttonRenderers[i].material = unlitLightMaterial;
                allButtons[u].gameObject.SetActive(true);
                allButtons[u].OnInteract += delegate () { LightsOutButtonGetsPressed(allButtons[u], u); return false; };
            }
            else
            {
                allButtons[i].gameObject.SetActive(false);
            }

        }
        MechanismLog(true, "Ruleseed Received - Initialization Complete");
    }


    void LightsOutButtonGetsPressed(KMSelectable pressedButtonSelectable, int pressedButtonIndex)
    {
        // Visual and sound feedback
        pressedButtonSelectable.AddInteractionPunch(0.5f);

        // Toggle this light
        onButtons[pressedButtonIndex] ^= true;
        buttonRenderers[pressedButtonIndex].material = onButtons[pressedButtonIndex] ? litLightMaterial : unlitLightMaterial;

        // Try to toggle other lights
        // Top
        if (pressedButtonIndex > 3)
        {
            if (enabledButtons[pressedButtonIndex-4])
            {
                onButtons[pressedButtonIndex - 4] ^= true;
                buttonRenderers[pressedButtonIndex - 4].material = onButtons[pressedButtonIndex - 4] ? litLightMaterial : unlitLightMaterial;
            }
        }
        // Bottom
        if (pressedButtonIndex < 12)
        {
            if (enabledButtons[pressedButtonIndex + 4])
            {
                onButtons[pressedButtonIndex + 4] ^= true;
                buttonRenderers[pressedButtonIndex + 4].material = onButtons[pressedButtonIndex + 4] ? litLightMaterial : unlitLightMaterial;
            }
        }
        // Left
        if (pressedButtonIndex % 4 != 0)
        {
            if (enabledButtons[pressedButtonIndex - 1])
            {
                onButtons[pressedButtonIndex - 1] ^= true;
                buttonRenderers[pressedButtonIndex - 1].material = onButtons[pressedButtonIndex - 1] ? litLightMaterial : unlitLightMaterial;
            }
        }
        // Right
        if (pressedButtonIndex %4 != 3)
        {
            if (enabledButtons[pressedButtonIndex +1])
            {
                onButtons[pressedButtonIndex +1] ^= true;
                buttonRenderers[pressedButtonIndex +1].material = onButtons[pressedButtonIndex +1] ? litLightMaterial : unlitLightMaterial;
            }
        }
    }

    bool PressedSubmitButton()
    {
        // Visual and sound feedback
        submitButton.AddInteractionPunch(0.5f);

        moduleScriptReference.ReceiveDigitFromInput(onButtons.Count(x => x == true));

        if (moduleScriptReference.moduleSolved)
        { return false; }

        return false;
    }
}