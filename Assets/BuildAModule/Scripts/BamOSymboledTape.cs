#pragma warning disable IDE0044
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BamOSymboledTape : BamOutput
{
    [SerializeField] Texture2D[] Symbols;
    [SerializeField] MeshRenderer[] symbolRenderers;
    float[] symbolRendererLerps;
    Material[] symbolMaterials;
    [SerializeField] MeshRenderer tapeRenderer;
    Material tapeMaterial;

    [SerializeField] GameObject[] otherGameObjectsToHide;

    readonly Vector3 startOfTape = new Vector3(-0.0212f, 0.006f, 0.0212f);
    readonly Vector3 endOfTape = new Vector3(0.0212f, 0.006f, -0.0212f);
    [SerializeField] Vector2 TapeScrollingSpeed = new Vector2(0, 0.2f);
    [SerializeField] float SymbolLerpScrollingSpeed = 0.08f;

    Texture2D[] texturesToShowInOrder;
    int currentShownTextureIndex;

    public override void HideSelf()
    {
        foreach (GameObject go in otherGameObjectsToHide)
        {
            go.SetActive(false);
        }

        foreach (var s in symbolRenderers)
        {
            s.gameObject.SetActive(false);
        }
    }

    public override KMSelectable[] InitializeMechanism()
    {
        // Show everything
        foreach (GameObject go in otherGameObjectsToHide)
        {
            go.SetActive(true);
        }

        symbolMaterials = new Material[3];
        for (int i = 0; i < 3; i ++)
        {
            symbolRenderers[i].gameObject.SetActive(true);
            symbolMaterials[i] = Instantiate<Material>(symbolRenderers[i].material);
            symbolRenderers[i].material = symbolMaterials[i];
        }

        tapeMaterial = Instantiate(tapeRenderer.material);
        tapeRenderer.material = tapeMaterial;

        MechanismLog(true, "Initialization Complete");
        return new KMSelectable[0];
    }

    public override void RuleSeedGotSelected()
    {
        // Once the Rule Seed has been decided, we can use the correct textures for each digit!!
        texturesToShowInOrder = new Texture2D[10];

        // To make it easy, index them first
        Dictionary<int, Texture2D[]> RuleseededTextures = new Dictionary<int, Texture2D[]>()
        {
            { 0, new Texture2D[3] },
            { 1, new Texture2D[3] },
            { 2, new Texture2D[3] },
            { 3, new Texture2D[3] },
            { 4, new Texture2D[3] },
            { 5, new Texture2D[3] },
            { 6, new Texture2D[3] },
            { 7, new Texture2D[3] },
            { 8, new Texture2D[3] },
            { 9, new Texture2D[3] }
        };
        
        for (int i = 0; i < 30; i ++)
        {
            if (RuleseededTextures[moduleScriptReference.symboledTapeTable[i]][0] == null)
            {
                RuleseededTextures[moduleScriptReference.symboledTapeTable[i]][0] = Symbols[i];
            }
            else if (RuleseededTextures[moduleScriptReference.symboledTapeTable[i]][1] == null)
            {
                RuleseededTextures[moduleScriptReference.symboledTapeTable[i]][1] = Symbols[i];
            }
            else
            {
                RuleseededTextures[moduleScriptReference.symboledTapeTable[i]][2] = Symbols[i];
            }
        }

        for (int i = 0; i < 10; i++)
        {
            texturesToShowInOrder[i] = RuleseededTextures[moduleScriptReference.startingDigitSequence[i]].PickRandom();
        }

        symbolRendererLerps = new float[3] { 0, 0.333333f, 0.666666f};
        // Start the symbols near the end of the tape, because I'm a gentle mod creator who respects their players
        currentShownTextureIndex = 9;
        symbolMaterials[0].SetTexture("_MainTex", texturesToShowInOrder[7]);
        symbolMaterials[1].SetTexture("_MainTex", texturesToShowInOrder[8]);
        symbolMaterials[2].SetTexture("_MainTex", texturesToShowInOrder[9]);

        MechanismLog(false, "Will show symbols on tape with indices {0}", texturesToShowInOrder.Select(x => x.name).Join());

        StartCoroutine(ScrollTapeAndShowSymbols());
    }


    IEnumerator ScrollTapeAndShowSymbols()
    {
        while (true)
        {
            // Scroll Tape
            tapeMaterial.SetTextureOffset("_MainTex", tapeMaterial.GetTextureOffset("_MainTex") + TapeScrollingSpeed * Time.deltaTime);

            // Scroll Sprites
            for (int i = 0; i < 3; i ++)
            {
                // Increment Scrolling
                symbolRendererLerps[i] += Time.deltaTime * SymbolLerpScrollingSpeed;
                // Arrived at the end!
                if (symbolRendererLerps[i] > 1)
                {
                    symbolRendererLerps[i] -= 1;

                    currentShownTextureIndex++;
                    if (currentShownTextureIndex == 10)
                    {
                        symbolRenderers[i].gameObject.SetActive(false);
                        currentShownTextureIndex = -1; // So the next one becomes index 0
                    }
                    else
                    {
                        symbolRenderers[i].gameObject.SetActive(true);
                        symbolMaterials[i].SetTexture("_MainTex", texturesToShowInOrder[currentShownTextureIndex]);
                    }
                }

                symbolRenderers[i].transform.localPosition = Vector3.Lerp(startOfTape, endOfTape, symbolRendererLerps[i]);
            }

            yield return new WaitForEndOfFrame();
        }
        
    }

}
