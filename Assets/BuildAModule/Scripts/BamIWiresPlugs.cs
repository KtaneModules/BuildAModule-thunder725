#pragma warning disable IDE0044
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class BamIWiresPlugs : BamInput {

	[SerializeField] WapWire[] wires;
	[SerializeField] WapPlug[] plugs;
    [SerializeField] GameObject sumCounterBackground, submitButtonObject;
    [SerializeField] TextMesh sumCounterText;
    [SerializeField] KMSelectable submitButtonSelectable;
    [SerializeField] AudioClip[] plugInSounds, selectingSounds;
    int[] plugValues;

    /// <summary> For the 3 wires, tells to which plug INDEX they are connected </summary>
    int[] wireConnectionIndices;
    int currentSelectedWire;
    int currentRunningSum;

    public override KMSelectable[] InitializeMechanism()
    {
        List<KMSelectable> selectables = new List<KMSelectable>();

        foreach (var plug in plugs)
        {
            selectables.Add(plug.wirePlugSelectable);
            plug.ShowSelf();
            plug.parentWiresAndPlugs = this;
        }
        foreach (var wire in wires)
        {
            selectables.Add(wire.dockedWireSelectable);
            wire.ShowSelf();
            wire.parentWiresAndPlugs = this;
        }

        sumCounterBackground.SetActive(true);
        submitButtonObject.SetActive(true);
        sumCounterText.gameObject.SetActive(true);

        submitButtonSelectable.OnInteract += SubmitButtonPressed;
        selectables.Add(submitButtonSelectable);

        currentSelectedWire = -1;
        wireConnectionIndices = new int[3] { -1, -1, -1 }; // Plug 0 exists, so don't use that

        sumCounterText.text = "";

        MechanismLog(true, "Initialization Complete");
        return selectables.ToArray();
    }

    public override void RuleSeedGotSelected()
    {
        plugValues = moduleScriptReference.wiresAndPlugsValues;

        for (int i = 0; i < 6; i ++)
        {
            plugs[i].value = plugValues[i];
            plugs[i].UpdateText();
        }
    }


    public override void HideSelf()
    {
        foreach (var plug in plugs)
        {
            plug.HideSelf();
        }
        foreach (var wire in wires)
        {
            wire.HideSelf();
        }

        sumCounterBackground.SetActive(false);
        submitButtonObject.SetActive(false);
        sumCounterText.gameObject.SetActive(false);
    }

	public void ReceiveWireInteraction(WapWire wire)
	{
        // When a docked wire gets clicked on.

        PlaySoundAndForget(selectingSounds.PickRandom());

        // If the currently selected wire is already this, dock it and unselect it
        if (currentSelectedWire == wire.wireIndex)
        {
            wire.ShowWireConnection(-1);
            wire.ShowBackDockedPlug();

            currentSelectedWire = -1;
            UpdateSelectedLight();

            MechanismLog(false, "Pressed on wire {0} again. Deselecting it.", wire.wireIndex);
            return;
        }

        // Otherwise, just select it!
        currentSelectedWire = wire.wireIndex;
        UpdateSelectedLight();
        MechanismLog(false, "Pressed on wire {0}. Selecting it.", wire.wireIndex);
    }

    public void ReceivePlugInteraction(WapPlug plug)
    {
        // When a plug gets clicked on, whether there's something plugged in or not.
        if (wireConnectionIndices.Contains(plug.plugIndex)) // This is if the plug already contains a Wire
        {
            if (currentSelectedWire == -1)// If we clicked on a plug that has a wire without any wire currently selected
            {
                // Select that wire!
                currentSelectedWire = Array.IndexOf(wireConnectionIndices, plug.plugIndex);
                UpdateSelectedLight();
                MechanismLog(false, "Pressed on plug {0} which had wire {1} plugged in without having any wire selected. Selecting it", plug.plugIndex, currentSelectedWire);
                PlaySoundAndForget(selectingSounds.PickRandom());
            }
            else // If we clicked on a plug containing a wire while selecting another wire already...
            {
                // Get the previous wire
                int previousWireIndex = Array.IndexOf(wireConnectionIndices, plug.plugIndex);

                // If "previous wire" and "selected wire" are the same: we double clicked, Unselect!
                if (previousWireIndex == currentSelectedWire)
                { 
                    MechanismLog(false, "Pressed on plug {0} which had wire {1} plugged in while having it already selected. Deselecting it", plug.plugIndex, currentSelectedWire);
                    currentSelectedWire = -1;
                    UpdateSelectedLight();
                    PlaySoundAndForget(selectingSounds.PickRandom());
                    return;
                }


                // Remove the previous connections of the previous wire and dock it back
                wires[previousWireIndex].ShowWireConnection(-1);
                wires[previousWireIndex].ShowBackDockedPlug();
                wireConnectionIndices[previousWireIndex] = -1;

                // If the currently selected wire was previously plugged somewhere else
                if (wireConnectionIndices[currentSelectedWire] != -1)
                {
                    // Remove that plug
                    plugs[wireConnectionIndices[currentSelectedWire]].HidePluggedWire();
                }

                // Then add the new one!
                wires[currentSelectedWire].HideDockedPlug();
                wireConnectionIndices[currentSelectedWire] = plug.plugIndex;
                wires[currentSelectedWire].ShowWireConnection(plug.plugIndex);
                plug.ShowPluggedWire();

                MechanismLog(false, "Pressed on plug {0} which had wire {1} plugged in while having wire {2} selected. Unplugging {2} and plugging {1} instead.",
                    plug.plugIndex, currentSelectedWire, previousWireIndex);

                // Deselect the previous wire!
                currentSelectedWire = -1;

                UpdateRunningSum();
                UpdateSelectedLight();

                // Sound & Feedback
                PlaySoundAndForget(plugInSounds.PickRandom());
                plug.wirePlugSelectable.AddInteractionPunch(0.5f);
            }

        }
        else // This is if the plug doesn't contain anything
        {
            if (currentSelectedWire == -1) // If we clicked on an empty plug without any wire selected
            {
                // Do nothing
                MechanismLog(false, "Pressed on empty plug {0} without any wire selected", plug.plugIndex);
            }
            else // If we clicked on an empty plug with a wire selected!
            {
                if (wireConnectionIndices[currentSelectedWire] == -1) // If the selected wire isn't connected to anything
                {
                    // Just connect the stuff!
                    wireConnectionIndices[currentSelectedWire] = plug.plugIndex;
                    wires[currentSelectedWire].HideDockedPlug();
                    wires[currentSelectedWire].ShowWireConnection(plug.plugIndex);
                    plug.ShowPluggedWire();

                    MechanismLog(false, "Pressed on plug {0} which had no wires plugged in while having wire {1} selected. Plugging {1}.",
                        plug.plugIndex, currentSelectedWire);

                    // Deselect the previous wire!
                    currentSelectedWire = -1;

                    UpdateRunningSum();
                    UpdateSelectedLight();

                    // Sound & Feedback
                    PlaySoundAndForget(plugInSounds.PickRandom());
                    plug.wirePlugSelectable.AddInteractionPunch(0.5f);
                }
                else // The Selected Wire was connected to another plug beforehand
                {
                    MechanismLog(false, "Pressed on plug {0} which had no wires plugged in while having wire {1} selected. Plugging {1} and unplugging it from its previous plug {2}.",
                        plug.plugIndex, currentSelectedWire, wireConnectionIndices[currentSelectedWire]);

                    // Remove the previous connection
                    // Wire visuals get removed automatically, so we just hide the plug instead.
                    plugs[wireConnectionIndices[currentSelectedWire]].HidePluggedWire();

                    // Then add the new one!
                    wireConnectionIndices[currentSelectedWire] = plug.plugIndex;
                    wires[currentSelectedWire].ShowWireConnection(plug.plugIndex);
                    plug.ShowPluggedWire();

                    // Deselect the previous wire!
                    currentSelectedWire = -1;

                    UpdateRunningSum();
                    UpdateSelectedLight();

                    // Sound & Feedback
                    PlaySoundAndForget(plugInSounds.PickRandom());
                    plug.wirePlugSelectable.AddInteractionPunch(0.5f);
                }
            }
        }
    }

    void UpdateSelectedLight()
    {
        for (int i = 0; i < 3; i ++)
        {
            wires[i].UpdateSelectedLight(currentSelectedWire == i);
        }
    }

    void UpdateRunningSum()
    {
        // We need all wires plugged in!
        if (wireConnectionIndices.Count(i => i == -1) > 0)
        {
            currentRunningSum = -1;
            sumCounterText.text = "";
            return;
        }

        currentRunningSum = wireConnectionIndices.Where(i => i != -1).Select(i => plugs[i].value).Sum();

        // We need the sum to be between 0 and 9 !!
        if (currentRunningSum < 0 || currentRunningSum > 9)
        {
            currentRunningSum = -1;
            sumCounterText.text = "";
            return;
        }

        sumCounterText.text = currentRunningSum.ToString();
    }

    bool SubmitButtonPressed()
    {
        // Visual and sound feedback
        moduleScriptReference.PlayBigButtonSound();
        StartButtonInteractionFeedback(submitButtonSelectable.transform, Axis.Y, 0.005f, 0.013f, 0.2f);
        submitButtonSelectable.AddInteractionPunch(1f);

        // Trying to submit something that's not good; won't give a strike but won't submit
        if (sumCounterText.text == "")
        {
            // I'll try to give you a helpful hint for the reason though!
            // We need all wires plugged in!
            if (wireConnectionIndices.Count(i => i == -1) > 0)
            {
                MechanismLog(true, "Not all of your wires are plugged in!");
                return false;
            }

            // We need the sum to be between 0 and 9 !!
            int _sum = wireConnectionIndices.Where(i => i != -1).Select(i => plugs[i].value).Sum();
            if (_sum < 0 || _sum > 9)
            {
                MechanismLog(true, "The sum of all of your wires is {0}, but it needs to be between 0 and 9 inclusive", _sum);
                return false;
            }

            MechanismLog(true, "We don't know why, but this submission wasn't accepted... Please report!");
            return false;
        }

        moduleScriptReference.ReceiveDigitFromInput(currentRunningSum);
        return false;
    }
}
