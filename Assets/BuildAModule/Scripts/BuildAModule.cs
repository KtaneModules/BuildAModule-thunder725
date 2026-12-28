#pragma warning disable IDE0044
using KModkit;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

public enum EOperator { Addition, Subtraction, Multiplication, DigitalRoot, XOR, Modulo, Power };
public enum EMechanism { Output, Input, Quirk };

public class BuildAModule : MonoBehaviour {

    // Bomb Data
    public KMBombModule thisModule;
    public KMRuleSeedable ruleseedManager;
    public MonoRandom overridenRuleSeed;
    public KMAudio audioManager;
    public KMBombInfo bombInfo;
    public KMSelectable moduleSelectable;

    [HideInInspector] public string serialNumber;



    // Visual Data
    [SerializeField] Animator moduleAnimator;
    [SerializeField] MeshRenderer[] submissionCounterLedRenderers;
    [SerializeField] GameObject submissionCounterLedParent;
    [SerializeField] Material submissionCounterLedMaterial;


    // Puzzle Data
    [HideInInspector] public int[] startingDigitSequence;
    [HideInInspector] public int[] finalDigitSequence;
    int nextExpectedDigitIndex;
    
    EOperator[][] operatorTable = new EOperator[9][]
    {
        new EOperator[2] { EOperator.Addition, EOperator.Subtraction },
        new EOperator[2] { EOperator.DigitalRoot, EOperator.Subtraction },
        new EOperator[2] { EOperator.Addition, EOperator.Multiplication },
        new EOperator[2] { EOperator.Multiplication, EOperator.Subtraction },
        new EOperator[2] { EOperator.DigitalRoot, EOperator.Addition },
        new EOperator[2] { EOperator.Subtraction, EOperator.Addition },
        new EOperator[2] { EOperator.DigitalRoot, EOperator.Multiplication },
        new EOperator[2] { EOperator.Subtraction, EOperator.DigitalRoot },
        new EOperator[2] { EOperator.Multiplication, EOperator.Addition },
    };
    EOperator[] selectedOperators;
    


    // Party Box
    [SerializeField] MeshRenderer[] partyBoxMechanismIconRenderers;
    Material[] partyBoxIconMaterials;
    [SerializeField] KMSelectable[] partyBoxMechanismSelectables;
    [SerializeField] GameObject partyBoxWholeSelectableBlocker;
    BamMechanism[] shownMechanisms;
    EMechanism nextSelection;

    [SerializeField] Transform PartyBoxTransform, ClipboardTransform;
    [SerializeField] Transform MovablePanelTransform;
    [SerializeField] GameObject[] ClipboardStrikethroughs;

    [SerializeField] AudioClip[] BoxOpeningSounds;
    [SerializeField] AudioClip MechanismSelectedSound;
    [SerializeField] AudioClip[] MechanismSelectedChimes;
    [SerializeField] AudioClip ModuleSolved;
    [SerializeField] AudioClip[] BigButtonSounds;



    // Mechanisms Data
    public List<BamMechanism> availableOutputs;
    public List<BamMechanism> availableInputs;
    public List<BamMechanism> availableQuirks;

    BamOutput selectedOutput;
    BamInput selectedInput;
    BamQuirk selectedQuirk;

    /// <summary> Strikes insta-kill the bomb </summary>
    [HideInInspector] public bool blackHoleBombPresent;
    /// <summary>
    /// Final pass of number crunching before the end
    /// </summary>
    [HideInInspector] public bool massiveWiresPresent;

    /// <summary>
    /// Inverted Pyramid inverts the operators and submission
    /// </summary>
    [HideInInspector] public bool invertedPyramidPresent;
    /// <summary>
    /// 20 Resistors Welded Together present, meaning digits must become unique
    /// </summary>
    [HideInInspector] public bool resistorsPresent;

    /// <summary>
    /// Clockwork Tower's digits, in the exact spot of 0123456789 in Rule Seed 1
    /// </summary>
    [HideInInspector] public int[] clockworkTowerDigit;

    /// <summary> The table of the Symboled Tape, as it can get Rule Seeded it's managed here </summary>
    [HideInInspector] public int[] symboledTapeTable;
    /// <summary> The table for the Lights Out, as it can get Rule Seeded it's managed here </summary>
    [HideInInspector] public int[] lightsOutTable;
    readonly int[][] possibleLightsOut = new int[10][]
    {
        new int[16]{ 1, 0, 1, 0, 1, 0, 0, 1, 0, 1, 1, 1, 1, 0, 1, 0 },
        new int[16]{ 1, 1, 0, 0, 1, 0, 1, 1, 1, 0, 1, 0, 0, 1, 0, 1 },
        new int[16]{ 1, 0, 1, 0, 0, 1, 1, 1, 0, 0, 1, 1, 0, 0, 1, 1 },
        new int[16]{ 1, 1, 0, 0, 1, 1, 1, 0, 0, 1, 1, 1, 0, 0, 1, 0 },
        new int[16]{ 1, 1, 0, 0, 1, 0, 1, 1, 0, 0, 1, 0, 1, 1, 0, 1 },
        new int[16]{ 0, 1, 0, 0, 1, 1, 0, 1, 0, 1, 1, 0, 1, 0, 1, 1 },
        new int[16]{ 1, 0, 1, 1, 1, 0, 0, 0, 0, 0, 1, 1, 1, 1, 1, 0 },
        new int[16]{ 1, 1, 0, 1, 1, 0, 1, 1, 1, 0, 0, 1, 0, 0, 0, 1 },
        new int[16]{ 0, 1, 0, 1, 0, 0, 1, 0, 0, 1, 1, 0, 1, 1, 1, 1 },
        new int[16]{ 0, 1, 1, 1, 0, 0, 1, 0, 1, 0, 0, 1, 0, 1, 1, 1 },
    };

    /// <summary>
    /// Table for the Tap Code Tapper, with the 9th item being 4 taps in a row
    /// </summary>
    [HideInInspector] public int[] tapCodeTable;

    [HideInInspector] public int[] wiresAndPlugsValues;
    readonly int[][] possibleWireAndPlugsValues = new int[5][]
    {
        new int[6]{+1, +2, +3, +5, -1, -4},
        new int[6]{+0, +1, +1, +3, +5, -1},
        new int[6]{+2, +2, +3, +4, -1, -3},
        new int[6]{+1, +3, +4, +5, -2, -3},
        new int[6]{+1, +2, +3, +4, -2, -3}
    };

    // A Massive Amount of Wires
    int massiveWiresOperator;
    int massiveWiresRepeats;

    // Parity Timer
    [HideInInspector] public int selectedParityTimerValue;




    // Used both as debug for quick playtesting, and as a way for mission-makers to specify which Mechanisms should appear
    public List<BamMechanism> forcedOutputs;
    public List<BamMechanism> forcedInputs;
    public List<BamMechanism> forcedQuirks;



    // Logging Data
    static int moduleIdCounter = 1;
    int moduleId;
    public bool moduleSolved;


    // =-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=
    //    Vanilla
    // =-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=

#pragma warning disable IDE0051 // Remove unused private members
    void Awake()
    {
        // Show or Hide other elements
        submissionCounterLedParent.SetActive(false);
        PartyBoxTransform.gameObject.SetActive(true);
        ClipboardTransform.gameObject.SetActive(true);

        // Hide all Mechanisms
        foreach (BamMechanism o in availableOutputs)
        {
            o.gameObject.SetActive(true);
            o.HideSelf();
        }
        foreach (BamMechanism i in availableInputs)
        {
            i.gameObject.SetActive(true);
            i.HideSelf();
        }
        foreach (BamMechanism q in availableQuirks)
        {
            q.gameObject.SetActive(true);
            q.HideSelf();
        }
        ClipboardStrikethroughs[0].SetActive(false);
        ClipboardStrikethroughs[1].SetActive(false);
        ClipboardStrikethroughs[2].SetActive(false);

        // Prepare the "On Activate" for when lights turn on
        thisModule.OnActivate += OnActivate;

        partyBoxIconMaterials = new Material[3];

        // Register party box interactables
        for (int i = 0; i < 3; i++)
        {
            int u = i;
            partyBoxMechanismSelectables[u].OnInteract += delegate () { SelectedMechanismInPartyBox(u); return false; };
            partyBoxIconMaterials[i] = Instantiate(partyBoxMechanismIconRenderers[i].material);
            partyBoxMechanismIconRenderers[i].material = partyBoxIconMaterials[i];
        }
        moduleSelectable.UpdateChildrenProperly();
    }

    // Use this for initialization
    void Start()
    {
        moduleId = moduleIdCounter++;

        serialNumber = bombInfo.GetSerialNumber();
    }


    void Update()
    {

    }
#pragma warning restore IDE0051 // Remove unused private members


    // On Activate is called when the lights turn on, which is perfect for opening the box!
    void OnActivate()
    {
        // Open the Party Box for Outputs
        nextSelection = EMechanism.Output;
        OpenPartyBox(nextSelection);
    }


    // =-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=
    //    Puzzle Generation
    // =-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=

    void GatherRuleSeed()
    {
        MonoRandom Rng;

        if (overridenRuleSeed != null)
        {
            Rng = overridenRuleSeed;

            ModuleLog(true, "Using Ruleseed {0} given by the Rule Seed Generator", Rng.Seed);
        }
        else
        {
            Rng = ruleseedManager.GetRNG();

            ModuleLog(true, "Using Ruleseed {0}", Rng.Seed);
        }
        


        if (Rng.Seed == 1)
        {
            selectedOperators = new EOperator[4] { EOperator.Addition, EOperator.Subtraction, EOperator.Multiplication, EOperator.DigitalRoot };

            // Even in ruleseed 1 it's shuffled because who cares
            symboledTapeTable = Rng.ShuffleFisherYates(new int[30] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 });
            ModuleLog(false, "Symboled Tape Table in reading order is {0}", symboledTapeTable.Join());

            // Lights Out is Set (not S.E.T.)
            lightsOutTable = new int[16] { 1, 0, 1, 0, 1, 0, 0, 1, 0, 1, 1, 1, 1, 0, 1, 0 };

            // Clockwork Tower
            clockworkTowerDigit = new int[10] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 };

            // Tap Code
            tapCodeTable = new int[10] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 0 };

            // Wires and Plugs
            wiresAndPlugsValues = new int[6] { 1, 3, -1, 5, -4, 2 };

            // A Massive Amount of Wires
            massiveWiresOperator = 0;
            massiveWiresRepeats = 0;

            // Parity Timer
            selectedParityTimerValue = 0;
            return;
        }

        // Operators Table
        selectedOperators = Rng.ShuffleFisherYates(new List<EOperator> { EOperator.Addition, EOperator.Subtraction, EOperator.Multiplication,
            EOperator.DigitalRoot, EOperator.XOR, EOperator.Modulo, EOperator.Power }).Take(4).ToArray();
        operatorTable = new EOperator[9][];

        ModuleLog(false, "The four Operators that can appear are {0}", selectedOperators.Join(", "));

        for (int i = 0; i < 9; i++)
        {
            operatorTable[i] = Rng.ShuffleFisherYates(new List<int>() { 0, 0, 1, 1, 2, 2, 3, 3 }).Take(2).Select(x => selectedOperators[x]).ToArray();
        }
        ModuleLog(false, "Operators Table is {0}", operatorTable.Select(x => x.Join(" ")).Join(" // "));


        // Symboled Tape
        symboledTapeTable = Rng.ShuffleFisherYates(new int[30] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 });
        ModuleLog(false, "Symboled Tape Table in reading order is {0}", symboledTapeTable.Join());


        // Lights Out
        lightsOutTable = possibleLightsOut[Rng.Next(0, possibleLightsOut.Length)];
        ModuleLog(false, "Lights Out Table in reading order is {0}", lightsOutTable.Join());


        // Clockwork Tower
        clockworkTowerDigit = Rng.ShuffleFisherYates(new int[10] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 });
        ModuleLog(false, "Clockwork Tower digits, in replacement of 0123456789, are {0}", clockworkTowerDigit.Join());

        // Tap Code
        tapCodeTable = Rng.ShuffleFisherYates(new int[10] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 0 });
        ModuleLog(false, "Tap Code table in reading order is {0}, with {1} being 4 taps in a row",
            tapCodeTable.Take(9).Join(), tapCodeTable[9]);

        // Wires and Plugs
        int[] _plugs = possibleWireAndPlugsValues[Rng.Next(0, possibleWireAndPlugsValues.Length)];
        wiresAndPlugsValues = Rng.ShuffleFisherYates(_plugs);
        ModuleLog(false, "Wire and Plugs values in order are {0}", wiresAndPlugsValues.Join());

        // A Massive Amount of Wires
        massiveWiresOperator = Rng.Next(0, 2);
        massiveWiresRepeats = Rng.Next(0, 4);
        ModuleLog(false, "A Massive Amount of Wires will use the {0} operator, and the 5 repeated digits will be {1}.",
            massiveWiresOperator == 0 ? "first" : "second",
            massiveWiresRepeats == 0 ? "the first 5 in order" :
            massiveWiresRepeats == 1 ? "the first 5 in reverse order" :
            massiveWiresRepeats == 2 ? "9 minus the first 5 in order" : "9 minus the first 5 in reverse order" );

        // Parity Timer
        selectedParityTimerValue = Rng.Next(0, 8);
        ModuleLog(false, "Parity Timer will verify the parity of the timer against the parity of {0}",
            selectedParityTimerValue == 0 ? "the digit you want to submit." :
            selectedParityTimerValue == 1 ? "the first digit of the Serial Number." :
            selectedParityTimerValue == 2 ? "the last digit of the Serial Number." :
            selectedParityTimerValue == 3 ? "the sum of all digits in the Serial Number." :
            selectedParityTimerValue == 4 ? "the first letter of the Serial Number (A1-Z26)." :
            selectedParityTimerValue == 5 ? "the last letter of the Serial Number (A1-Z26)." :
            selectedParityTimerValue == 6 ? "the first digit of the Rule Seed." : "the last digit of the Rule Seed."
            );
    }

    void GenerateStartingSequence()
    {
        startingDigitSequence = new int[10];
        for (int i = 0; i < 10; i++)
        {
            startingDigitSequence[i] = Random.Range(0, 10);
        }

        ModuleLog(true, "Starting Digit Sequence is {0}", startingDigitSequence.Join(""));
    }

    void GenerateChecksumPuzzle()
    {
        // Rule Seed!!
        GatherRuleSeed();

        selectedInput.RuleSeedGotSelected();
        selectedOutput.RuleSeedGotSelected();
        selectedQuirk.RuleSeedGotSelected();



        EOperator[] operatorsToApply = operatorTable[GetIndexInOperatorsTable()];
        int[] subsequentSequence = startingDigitSequence;

        if (invertedPyramidPresent == true)
        {
            ModuleLog(true, "Operators to apply are {0}, but the Inverted Pyramid reverses them to {1}",
                operatorsToApply.Join(), operatorsToApply.Reverse().Join());
            for (int i = 0; i < 2; i++)
            {
                subsequentSequence = ApplyOperatorToSequence(subsequentSequence, operatorsToApply[1-i]);
            }
        }
        else
        {
            ModuleLog(true, "Operators to apply are {0}", operatorsToApply.Join());
            for (int i = 0; i < 2; i++)
            {
                subsequentSequence = ApplyOperatorToSequence(subsequentSequence, operatorsToApply[i]);
            }
        }
        


        if (massiveWiresPresent)
        {
            // Use massiveWiresOperator as this can be Rule Seeded to use the first or second once more
            ModuleLog(true, "A Massive Amount of Wires is present, so {0} will be applied once more",
                operatorsToApply[massiveWiresOperator].ToString());
            subsequentSequence = ApplyWireHalfOperatorToSequence(subsequentSequence, operatorsToApply[massiveWiresOperator]);
        }
        
        finalDigitSequence = subsequentSequence;
        nextExpectedDigitIndex = 0;
        if (invertedPyramidPresent == true)
        {
            finalDigitSequence = finalDigitSequence.Reverse().ToArray();
            ModuleLog(true, "Final Digit Sequence to submit is {0}, but the Inverted Pyramid reverses it to {1}", subsequentSequence.Join(""), finalDigitSequence.Join(""));
        }
        else
        {
            ModuleLog(true, "Final Digit Sequence to submit is {0}", finalDigitSequence.Join(""));
        }
        
    }

    int GetIndexInOperatorsTable()
    {
        int index = 0;

        // Second character is the row 012 (gets *3)
        char _c = serialNumber[1];
        if (BamExtensions.oddLetters.Contains(_c))
        {
            index = 3;
        }
        else if (BamExtensions.evenLetters.Contains(_c))
        {
            index = 6;
        }

        // First character is the column 012
        _c = serialNumber[0];
        if (BamExtensions.oddLetters.Contains(_c))
        {
            index += 1;
        }
        else if (BamExtensions.evenLetters.Contains(_c))
        {
            index += 2;
        }

        return index;
    }

    int[] ApplyOperatorToSequence(int[] initialSequence, EOperator _operator)
    {
        ModuleLog(true, "Applying the operator {0} to the sequence {1}", _operator, initialSequence.Join(""));
        int[] _return = new int[10];

        // Split the sequence into two subsequences
        int[] smallerDigits = new int[5];
        int[] biggerDigits = new int[5];

        for (int i = 0; i < 5; i ++)
        {
            if (initialSequence[2*i] >  initialSequence[2*i+1])
            {
                biggerDigits[i] = initialSequence[2*i];
                smallerDigits[i] = initialSequence[2*i+1];
            }
            else
            {
                smallerDigits[i] = initialSequence[2 * i];
                biggerDigits[i] = initialSequence[2 * i + 1];
            }
        }
        ModuleLog(true, "Split the sequence into the bigger {0} and the smaller {1} strings", biggerDigits.Join(""), smallerDigits.Join(""));


        // Do the math
        for (int i = 0; i < 5; i ++)
        {
            switch(_operator)
            {
                case EOperator.Addition:
                    _return[2 * i] = (biggerDigits[i] + smallerDigits[i])%10;
                    _return[2 * i + 1] = (biggerDigits[i] + smallerDigits[(i+1)%5])%10;
                    break;

                case EOperator.Subtraction:
                    _return[2 * i] = Mathf.Abs(biggerDigits[i] - smallerDigits[i])%10;
                    _return[2 * i + 1] = Mathf.Abs(biggerDigits[i] - smallerDigits[(i+1)%5])%10;
                    break;

                case EOperator.Multiplication:
                    _return[2 * i] = (biggerDigits[i] * smallerDigits[i])%10;
                    _return[2 * i + 1] = (biggerDigits[i] * smallerDigits[(i+1)%5])%10;
                    break;

                case EOperator.DigitalRoot:
                    _return[2 * i] = BamExtensions.DigitalRoot(biggerDigits[i] + smallerDigits[i]);
                    _return[2 * i + 1] = BamExtensions.DigitalRoot(biggerDigits[i] + smallerDigits[(i+1)%5]);
                    break;

                case EOperator.XOR:
                    _return[2 * i] = (biggerDigits[i] ^ smallerDigits[i])%10;
                    _return[2 * i + 1] = (biggerDigits[i] ^ smallerDigits[(i+1)%5])%10;
                    break;

                case EOperator.Modulo:
                    // x%0 => x     x%1 => 0
                    _return[2 * i] = BamExtensions.Modulo(biggerDigits[i], smallerDigits[i]);
                    _return[2 * i + 1] = BamExtensions.Modulo(biggerDigits[i], smallerDigits[(i+1)%5]);
                    break;

                case EOperator.Power:
                    _return[2 * i] = (int)Mathf.Pow(biggerDigits[i], smallerDigits[i])%10;
                    _return[2 * i + 1] = (int)Mathf.Pow(biggerDigits[i], smallerDigits[(i+1)%5])%10;
                    break;


            }
        }

        if (resistorsPresent)
        {
            // Save the sequence before modification
            int[] previousReturn = _return.ToArray();
            List<int> presentDigits = new List<int>();

            // For each digit
            for (int i = 0; i < 10; i ++)
            {
                int digit = previousReturn[i];

                // If it's already present, update it
                while (presentDigits.Contains(digit))
                {
                    digit = (digit + 1) % 10;
                }

                // Then save it at the end
                presentDigits.Add(digit);
                _return[i] = digit;
            }


            ModuleLog(true, "Resulting sequence is {0}; but with the presence of 20 Resistors Welded Together, it becomes {1}",
                previousReturn.Join(""), _return.Join(""));
        }
        else
        {
            ModuleLog(true, "Resulting sequence is {0}", _return.Join(""));
        }

        

        return _return;
    }


    int[] ApplyWireHalfOperatorToSequence(int[] initialSequence, EOperator _operator)
    {
        ModuleLog(true, "Half-Applying the operator {0} to the sequence {1}", _operator, initialSequence.Join(""));
        int[] _return = new int[10] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };

        // Split the sequence into two subsequences
        int[] smallerDigits = new int[5];
        int[] biggerDigits = new int[5];

        for (int i = 0; i < 5; i++)
        {
            if (initialSequence[2 * i] > initialSequence[2 * i + 1])
            {
                biggerDigits[i] = initialSequence[2 * i];
                smallerDigits[i] = initialSequence[2 * i + 1];
            }
            else
            {
                smallerDigits[i] = initialSequence[2 * i];
                biggerDigits[i] = initialSequence[2 * i + 1];
            }
        }
        ModuleLog(true, "Split the sequence into the bigger {0} and the smaller {1} strings", biggerDigits.Join(""), smallerDigits.Join(""));


        // Do the math
        for (int i = 0; i < 5; i++)
        {
            switch (_operator)
            {
                case EOperator.Addition:
                    _return[i] = (biggerDigits[i] + smallerDigits[i]) % 10;
                    break;

                case EOperator.Subtraction:
                    _return[i] = Mathf.Abs(biggerDigits[i] - smallerDigits[i]) % 10;
                    break;

                case EOperator.Multiplication:
                    _return[i] = (biggerDigits[i] * smallerDigits[i]) % 10;
                    break;

                case EOperator.DigitalRoot:
                    _return[i] = BamExtensions.DigitalRoot(biggerDigits[i] + smallerDigits[i]);
                    break;

                case EOperator.XOR:
                    _return[i] = (biggerDigits[i] ^ smallerDigits[i]) % 10;
                    break;

                case EOperator.Modulo:
                    // x%0 => x     x%1 => 0
                    _return[i] = BamExtensions.Modulo(biggerDigits[i], smallerDigits[i]);
                    break;

                case EOperator.Power:
                    _return[i] = (int)Mathf.Pow(biggerDigits[i], smallerDigits[i]) % 10;
                    break;
            }
        }


        for (int i = 0; i < 5; i ++)
        {
            switch (massiveWiresRepeats)
            {
                case 0: // Digits are repeated in order
                    _return[i + 5] = _return[i];
                    break;
                
                case 1: // Digits are repeated in reverse order
                    _return[9 - i] = _return[i];
                    break;

                case 2: // Digits are repeated in order, but using 9- that digit
                    _return[i + 5] = 9 - _return[i];
                    break;

                case 3: // Digits are repeated in reverse order, but using 9- that digit
                    _return[9 - i] = 9 - _return[i];
                    break;

                default:
                    ModuleLog(true, "UNKNOWN MASSIVE WIRES REPEATS VALUE: '{0}'. SOLVING MODULE. PLEASE REPORT TO thunder725",
                        massiveWiresRepeats);
                    ModuleShouldSolve();
                    return _return;
            }
        }

        ModuleLog(true, "Resulting sequence is {0}", _return.Join(""));

        return _return;
    }


    // =-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=
    //    Mechanism Management
    // =-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=

    void OpenPartyBox(EMechanism mechanismType)
    {
        // Disable the hitbox that blocks all selectables
        partyBoxWholeSelectableBlocker.SetActive(false);

        // Determine which 3 Mechanisms are gonna be summoned
        // while using the "Must Be Present" debug tools
        shownMechanisms = null;
        List<BamMechanism> forcedMechanisms;
        List<BamMechanism> availableMechanisms;

        switch (mechanismType)
        {
            case EMechanism.Output:
                forcedMechanisms = forcedOutputs;
                availableMechanisms = availableOutputs;
                break;

            // Repeat ditto for the other cases!
            case EMechanism.Input:
                forcedMechanisms = forcedInputs;
                availableMechanisms = availableInputs;
                break;

            case EMechanism.Quirk:
                forcedMechanisms = forcedQuirks;
                availableMechanisms = availableQuirks;
                break;

            default:
                ModuleLog(true, "Received unknown Mechanism Type to open Party Box: {0}. Solving module.", mechanismType);
                ModuleShouldSolve();
                return;
        }

        // Verify the Forced Mechanism Count for this type
        if (forcedMechanisms.Count(m => m != null) > 0)
        {
            ModuleLog(true, "Some {0} have been forced to appear: {1}",
                mechanismType.ToString(), forcedMechanisms.Select(m => m.mechanismName).Join(" // "));

            // They must all be of the expected type
            if (forcedMechanisms.Count(m => m.mechanismType != mechanismType) != 0)
            {
                ModuleLog(true, "This list will be ignored as the following mechanisms aren't actually {0}: {1}",
                    mechanismType.ToString(),
                    forcedMechanisms.Where(m => m.mechanismType != mechanismType).Select(m => m.mechanismName).Join(" // "));
                shownMechanisms = availableMechanisms.Shuffle().Take(3).ToArray();
                
                goto mechanismsHaveBeenChosen;
            }

            // There must not be more than 3
            if (forcedMechanisms.Count(m => m != null) > 3)
            {
                ModuleLog(true, "That is more than 3, so this list will be ignored");
                shownMechanisms = availableMechanisms.Shuffle().Take(3).ToArray();
                goto mechanismsHaveBeenChosen;
            }

            // Fill the list with other possibilities until there are 3 exactly
            List<BamMechanism> _shownMechs = forcedMechanisms;
            for (int i = _shownMechs.Count - 3; i < 0; i++)
            {
                _shownMechs.Add(availableMechanisms.Where(m => _shownMechs.Contains(m) == false).PickRandom());
            }

            // Shuffle and apply
            shownMechanisms = _shownMechs.Shuffle().ToArray();
            goto mechanismsHaveBeenChosen;
        }

        // If no mechanisms have been forced, just pick 3
        shownMechanisms = availableMechanisms.Shuffle().Take(3).ToArray();


    mechanismsHaveBeenChosen:
        ModuleLog(true, "Opening the Box to show your available {0}s! Your options are {1}!!", mechanismType.ToString(), shownMechanisms.Select(x => x.mechanismName).Join(", "));

        // Show them inside of the box
        for (int i = 0; i < 3; i ++)
        {
            partyBoxMechanismIconRenderers[i].gameObject.SetActive(true);
            partyBoxIconMaterials[i].SetTexture("_MainTex", shownMechanisms[i].partyBoxIcon);
        }

        // Open the box
        PlaySoundAndForget(BoxOpeningSounds.PickRandom());
        moduleAnimator.Play("PartyBoxOpening");
    }

    void ClosePartyBox()
    {
        // Re-enable the hitbox that blocks all selectables
        partyBoxWholeSelectableBlocker.SetActive(true);

        // Hide the textures
        for (int i = 0; i < 3; i++)
        {
            partyBoxMechanismIconRenderers[i].gameObject.SetActive(false);
        }

        // Close the box
        moduleAnimator.Play("PartyBoxClosing");

        switch (nextSelection)
        {
            case EMechanism.Output: 
                nextSelection = EMechanism.Input;
                StartCoroutine(WaitBeforeReopeningBox());
                break;

            case EMechanism.Input: 
                nextSelection = EMechanism.Quirk;
                StartCoroutine(WaitBeforeReopeningBox());
                break;

            case EMechanism.Quirk:
                StartCoroutine(BringSelectedMechanismsUp());
                break;
        }
    }

    IEnumerator WaitBeforeReopeningBox()
    {
        yield return new WaitForSeconds(.8f);
        OpenPartyBox(nextSelection);
    }

    void SelectedMechanismInPartyBox(int mechanismIndex)
    {
        PlaySoundAndForget(MechanismSelectedSound);
        ModuleLog(true, "You picked {0}.", shownMechanisms[mechanismIndex].mechanismName);

        switch (nextSelection)
        {
            case EMechanism.Output:
                selectedOutput = (BamOutput)shownMechanisms[mechanismIndex];
                ClipboardStrikethroughs[0].SetActive(true);
                PlaySoundAndForget(MechanismSelectedChimes[0]);
                break;

            case EMechanism.Input:
                selectedInput = (BamInput)shownMechanisms[mechanismIndex];
                ClipboardStrikethroughs[1].SetActive(true);
                PlaySoundAndForget(MechanismSelectedChimes[1]);
                break;

            case EMechanism.Quirk:
                selectedQuirk = (BamQuirk)shownMechanisms[mechanismIndex];
                ClipboardStrikethroughs[2].SetActive(true);
                PlaySoundAndForget(MechanismSelectedChimes[2]);
                break;
        }

        ClosePartyBox();
    }

    IEnumerator BringSelectedMechanismsUp()
    {
        // Wait for the box to properly close
        yield return new WaitForSeconds(.5f);

        // Attach the selected objects to the panel to simulate movement only on those
        selectedOutput.transform.SetParent(MovablePanelTransform, true);
        selectedInput.transform.SetParent(MovablePanelTransform, true);
        selectedQuirk.transform.SetParent(MovablePanelTransform, true);

        PartyBoxTransform.localPosition = new Vector3(0.02f, 0f, 0.02f);

        // Bring the whole panel down
        moduleAnimator.Play("PanelMoveDown");
        audioManager.PlayGameSoundAtTransform(KMSoundOverride.SoundEffect.WireSequenceMechanism, transform);

        yield return new WaitForSeconds(1.5f);



        // Initialize Mechanisms
        // Some mechanisms need the sequence to initialize themselves correctly,
        // so generate it beforehand to have it available
        GenerateStartingSequence();
        InitializeMechanisms();
        GenerateChecksumPuzzle();

        // Hide Party Box and Clipboard
        PartyBoxTransform.gameObject.SetActive(false);
        ClipboardTransform.gameObject.SetActive(false);

        // Show the Stage Counter
        submissionCounterLedParent.SetActive(true);

        // Bring the panel back up
        moduleAnimator.Play("PanelMoveUp");
    }

    public int GetExpectedNextDigit()
    {
        return finalDigitSequence[nextExpectedDigitIndex];
    }

    /// <summary> Returns true if the digit was correct </summary>
    public bool ReceiveDigitFromInput(int digit)
    {
        if (moduleSolved)
        { return false; }

        // Check with the Quirk if receiving a digit is accepted or not (Timer or Cookie restrictions for example)
        if (selectedQuirk.ModuleReceivedDigit(digit) == false)
        {
            ModuleLog(true, "You tried to submit a {0}, but the Quirk rejected the input!", digit);
            ModuleShouldStrike();
            return false;
        }

        // Verify the submitted digit
        if (digit != GetExpectedNextDigit())
        {
            ModuleLog(true, "You submitted a {0}, but the module expected a {1}!!! STRIKE!!!", digit, finalDigitSequence[nextExpectedDigitIndex]);
            ModuleShouldStrike();
            return false;
        }

        // Feedbacks
        submissionCounterLedRenderers[nextExpectedDigitIndex].material = submissionCounterLedMaterial;

        // Send successful digit, for example Cookies only require a new cookie on successful digit, not on all digits
        selectedQuirk.ModuleReceivedSuccessfulDigit();

        // Check for Solve!!
        nextExpectedDigitIndex++;
        if (nextExpectedDigitIndex == 10)
        {
            ModuleLog(true, "You submitted a {0}, which is valid. That was all!", digit);
            ModuleShouldSolve();
            return true;
        }

        ModuleLog(true, "You submitted a {0}, which is valid.", digit);
        return true;
    }


    void InitializeMechanisms()
    {
        List<KMSelectable> selectablesToAdd = new List<KMSelectable>();

        selectablesToAdd.AddRange(selectedOutput.InitializeMechanism());
        selectablesToAdd.AddRange(selectedInput.InitializeMechanism());
        selectablesToAdd.AddRange(selectedQuirk.InitializeMechanism());

        // Gather and attach their KMSelectables
        moduleSelectable.Children = selectablesToAdd.ToArray();

        foreach (KMSelectable selectable in moduleSelectable.Children)
        {
            selectable.Parent = moduleSelectable;
        }

        moduleSelectable.UpdateChildrenProperly();
    }


    // =-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=
    //    Usual Module Business
    // =-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=

    public void ModuleShouldStrike()
    {
        ModuleLog(true, "!! Strike Delivered !!");

        if (blackHoleBombPresent)
        {
            ModuleLog(true, "The Black Hole Bomb Quirk is present, which turns every Strikes into bomb detonations.");
            DieByBlackHoleBomb();
            return;
        }
        thisModule.HandleStrike();
    }

    void DieByBlackHoleBomb()
    {
        // Code credit to Julie from the module CountingSheep
        // This is a shameful direct copy-paste of her work, I didn't do anything meaningful to it!
        try
        {
            var bomb = GetComponentInParent(ReflectionHelper.FindGameType("Bomb"));

            float elapsed = bomb
                .CallMethod<object>("GetTimer")
                .GetValue<float>("TimeElapsed");

            var recordManager = ReflectionHelper
                .FindGameType("Assets.Scripts.Records.RecordManager")
                .GetValue<object>("Instance");

            var strikes = recordManager
                .CallMethod<object>("GetCurrentRecord")
                .GetValue<Array>("Strikes");

            var strike = Activator.CreateInstance(ReflectionHelper.FindGameType("Assets.Scripts.Records.StrikeSource"));
            strike.SetValue("ComponentType", 16); // 16 = Mod
            strike.SetValue("InteractionType", 0); // 0 = PushButton
            strike.SetValue("Time", elapsed);
            strike.SetValue("ComponentName", thisModule.ModuleDisplayName);

            strikes.SetValue(strike, strikes.Length - 1);

            // 1 = ExplodedDueToStrikes
            recordManager.CallMethod("SetResult", 1, elapsed, ReflectionHelper.FindGameType("SceneManager").GetValue<object>("Instance").GetValue<object>("GameplayState").CallMethod<float>("GetElapsedRealTime"));

            bomb.CallMethod("Detonate");
        }
        catch (Exception e)
        {
            ModuleLog(true, "Failed to detonate the bomb: {0}", e);
            thisModule.HandleStrike();
        }
    }

    void ModuleShouldSolve()
    {
        ModuleLog(true, "Module Solved!");

        PlaySoundAndForget(ModuleSolved);

        selectedOutput.ReceiveModuleSolve();
        selectedInput.ReceiveModuleSolve();
        selectedQuirk.ReceiveModuleSolve();

        moduleSolved = true;
        thisModule.HandlePass();
    }

    public void PlaySoundAndForget(AudioClip soundToPlay)
    {
        audioManager.PlaySoundAtTransform(soundToPlay.name, transform);
    }

    public void PlayBigButtonSound()
    {
        PlaySoundAndForget(BigButtonSounds.PickRandom());
    }

    // =-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=
    //    Logging
    // =-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=


    public void ModuleLog(bool LogInLfa, string message, params object[] args)
    {
        if (LogInLfa)
        { Debug.LogFormat("[Build-A-Module #{0}] {1}", moduleId, string.Format(message, args)); }
        else
        { Debug.LogFormat("<Build-A-Module #{0}> {1}", moduleId, string.Format(message, args)); }
    }


    // =-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=
    //    Twitch Plays
    // =-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=

// Twitch Plays will happen at some point post-Secret Santa,
// Because I'm under a time limit, and this will be a multi-week endeavor

#pragma warning disable IDE0051 // Remove unused private members
//    private readonly string TwitchHelpMessage = @"“!{0} EE” ";
//
//    IEnumerator ProcessTwitchCommand(string command)
//    {
//        // Credit to Royal_Flu$h for this line 
//        var commandParts = command.ToLowerInvariant().Split(new[] { ' ', ',', ';', '-' }, StringSplitOptions.RemoveEmptyEntries).ToList();
//
//        if (commandParts.Count == 0)
//        { }
//
//        ModuleLog(false, "Received the command ''{0}''", command);
//
//        yield break;
//    }
//
//    IEnumerator TwitchHandleForcedSolve()
//    {
//        ModuleLog(true, "Received Twitch Plays Forced Solve");
//
//        yield return null;
//    }

#pragma warning restore IDE0051 // Remove unused private members

}
