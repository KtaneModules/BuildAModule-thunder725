#pragma warning disable IDE0044
using UnityEngine;

public class WapPlug : MonoBehaviour {

	[SerializeField] GameObject wirePluggedInObject, emptyPlugObject, textObject;
    public KMSelectable wirePlugSelectable;
    public int value;
    public int plugIndex;
    [HideInInspector] public BamIWiresPlugs parentWiresAndPlugs;
    [SerializeField] TextMesh text;

    public void HideSelf()
    {
        wirePluggedInObject.SetActive(false);
        emptyPlugObject.SetActive(false);
        textObject.SetActive(false);
    }

    public void ShowSelf()
    {
        emptyPlugObject.SetActive(true);
        textObject.SetActive(true);

        wirePlugSelectable.OnInteract += PlugGetsPressed;
    }

    bool PlugGetsPressed()
    {
        parentWiresAndPlugs.ReceivePlugInteraction(this);
        return false;
    }

    public void HidePluggedWire()
    {
        wirePluggedInObject.SetActive(false);
    }

    public void ShowPluggedWire()
    {
        wirePluggedInObject.SetActive(true);
    }

    public void UpdateText()
    {
        text.text = string.Format("{0}{1}", Mathf.Sign(value) == -1 ? "-" : "+", Mathf.Abs(value));
    }
}
