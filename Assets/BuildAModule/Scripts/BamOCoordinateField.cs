#pragma warning disable IDE0044
using System.Linq;
using UnityEngine;

public class BamOCoordinateField : BamOutput {
    enum Format { SquareBracket, Coordinate, AngledBrckets, Comma, Parentheses, DashedCoordinate, Quotes, ForwardSlash, SquareBracketCount, Ordinal, Hashtag, Chinese };
    [SerializeField] KMSelectable LeftArrow, RightArrow;
    [SerializeField] TextMesh screenText;
    [SerializeField] Transform progressBarCube;
    [SerializeField] AudioClip nextCoordinate, previousCoordinate;

    char[] letters = new char[3] { 'A', 'B', 'C' };
    string[] ordinals = new string[9] { "1st", "2nd", "3rd", "4th", "5th", "6th", "7th", "8th", "9th"};
    char[] chinese = new char[10] { '十', '一', '二', '三', '四', '五', '六', '七', '八', '九' };


    int currentShownCoordinateId;

    string[] coordinatesToShow;
    Format[] formatsToShow;

    public override void HideSelf()
    {
        gameObject.SetActive(false);
        LeftArrow.gameObject.SetActive(false);
        RightArrow.gameObject.SetActive(false);
        screenText.gameObject.SetActive(false);
    }

    public override KMSelectable[] InitializeMechanism()
    {
        gameObject.SetActive(true);
        LeftArrow.gameObject.SetActive(true);
        RightArrow.gameObject.SetActive(true);
        screenText.gameObject.SetActive(true);

        LeftArrow.OnInteract += LeftButtonPressed;
        RightArrow.OnInteract += RightButtonPressed;

        GenerateAndFormatAllCoordinates();

        MechanismLog(true, "All coordinates that will be shown: {0}", coordinatesToShow.Join(" // "));

        UpdateCoordinateScreen(coordinatesToShow[0]);

        MechanismLog(true, "Initialization Complete");
        return new KMSelectable[2] { LeftArrow, RightArrow };
    }

    void GenerateAndFormatAllCoordinates()
    {
        int[] digitToShow = moduleScriptReference.startingDigitSequence;
        coordinatesToShow = new string[10];

        // Allow some repeatition, but not too much
        formatsToShow = new Format[12 * 3]
        {
            Format.SquareBracket, Format.Coordinate, Format.AngledBrckets, Format.Comma, Format.Parentheses, Format.DashedCoordinate, Format.Quotes,
            Format.ForwardSlash, Format.SquareBracketCount, Format.Ordinal, Format.Hashtag, Format.Chinese,
            Format.SquareBracket, Format.Coordinate, Format.AngledBrckets, Format.Comma, Format.Parentheses, Format.DashedCoordinate, Format.Quotes,
            Format.ForwardSlash, Format.SquareBracketCount, Format.Ordinal, Format.Hashtag, Format.Chinese,
            Format.SquareBracket, Format.Coordinate, Format.AngledBrckets, Format.Comma, Format.Parentheses, Format.DashedCoordinate, Format.Quotes,
            Format.ForwardSlash, Format.SquareBracketCount, Format.Ordinal, Format.Hashtag, Format.Chinese
        }.Shuffle().Take(10).ToArray();

        for (int i = 0; i < 10; i ++)
        {
            int digit = digitToShow[i];

            if (digit == 0)
            {
                coordinatesToShow[i] = FormatOneZeroDigit(formatsToShow[i]);
            }
            else
            {
                coordinatesToShow[i] = FormatOneRegularDigit(digitToShow[i], formatsToShow[i]);
            }
            
        }
    }

    string FormatOneRegularDigit(int digit, Format format)
    {
        switch (format)
        {
            case Format.SquareBracket: // [x, y], topleft (1) is [0, 0], bottomright (9) is [2,2]
                return string.Format("[{0},{1}]", (digit - 1) % 3, (digit - 1) / 3);

            case Format.Coordinate: // LetterNumber, topleft(1) is A1, bottomright(9) is C3
                return string.Format("{0}{1}", letters[(digit - 1) % 3], ((digit - 1) / 3) + 1);

            case Format.AngledBrckets: // <y, x>, topleft (1) is <0,0>, bottomright, is <2,2> but it's Row then Col
                return string.Format("<{1},{0}>", (digit - 1) % 3, (digit - 1) / 3);

            case Format.Comma: // y,x; topleft (1) is 1,1; bottomright, is 3,3; but it's in Row then Col
                return string.Format("{1},{0}", ((digit - 1) % 3) + 1, ((digit - 1) / 3) + 1);

            case Format.Parentheses: // (x,y); topleft (1) is (0,2), bottomright(9) is (2,0); it goes up
                return string.Format("({0},{1})", (digit - 1) % 3, 2-((digit - 1) / 3));

            case Format.DashedCoordinate: // Letter-Number, topleft(1) is A-3, bottomright(9) is C-1; it goes up
                return string.Format("{0}-{1}", letters[(digit - 1) % 3], 3-((digit - 1) / 3));

            case Format.Quotes: // “y, x”, topleft (1) is “0,2”, bottomright, is “2,0” but it's Row then Col
                return string.Format("“{1},{0}”", (digit - 1) % 3, 2-((digit - 1) / 3));

            case Format.ForwardSlash: // y/x; topleft (1) is 1/3; bottomright, is 3/1; but it's in Row then Col
                return string.Format("{1}/{0}", ((digit - 1) % 3) + 1, 3-((digit - 1) / 3));

            case Format.SquareBracketCount: // [x], cell number in reading order starting at [0]
                return string.Format("[{0}]", digit - 1);

            case Format.Ordinal: // xth, cell number in a reading order, 1st, 2nd, 3rd, 4th,
                return ordinals[digit - 1];

            case Format.Hashtag: // #x, cell number in reading order going upwards, bottomleft is #1
                return string.Format("#{0}", 1 + (digit - 1) % 3 + 3 * (2 - ((digit - 1) / 3)));

            case Format.Chinese: // 四, cell number in Chinese order (top right, going down then left). topleft(1) is 七, bottomright(9) is 三
                return chinese[1 + ((digit - 1) / 3) + 3 * (2 - ((digit - 1) % 3))] + "";

            default:
                MechanismLog(true, "Recived unknown format: ''{0}''. Using default Coordinate instead", format.ToString() );
                return FormatOneRegularDigit(digit, Format.Coordinate);
        }
    }

    // 0 is special because it needs to display stuff outside of the grid, on the left or right, so more specific formatting is needed!
    string FormatOneZeroDigit(Format format)
    {
        // For cases with multiple values, use this!
        float value = UnityEngine.Random.value;
        int digit = UnityEngine.Random.Range(0, 3); // Random that's ether 0 1 or 2

        switch (format)
        {
            case Format.SquareBracket: // [0,0], put a 3 somewhere and a value (012) else
                return value > 0.5f ? "[3," + digit + "]" : "[" + digit + ",3]";

            case Format.Coordinate: // A1, use D or 4
                digit++;
                return value > 0.5f ? "D" + digit : letters[digit - 1] + "4";

            case Format.AngledBrckets: // <0,0>, put a 3 somewhere and a value (012) else
                return value > 0.5f ? "<3," + digit + ">" : "<" + digit + ",3>";

            case Format.Comma: // 1,1, put a 0 or 4 somewhere, and a value (123) else
                digit++;
                return value > 0.5f ? (value > 0.75 ? digit + ",0" : "0," + digit) : (value > 0.25f ? digit + ",4" : "4," + digit);

            case Format.Parentheses: // (0,0), put a 3 somewhere and a value (012) somewhere else
                return value > 0.5f ? "(3," + digit + ")" : "(" + digit + ",3)";

            case Format.DashedCoordinate: // A-1, use D or 4
                digit++;
                return value > 0.5f ? "D-"+digit : letters[digit-1] + "-4";

            case Format.Quotes: // Return a value(012) with a 3
                return value > 0.5f ? digit + ",0" : "0," + digit;

            case Format.ForwardSlash: // Return either a value(123) with a 0, or a value(123) with a 4, in any place
                digit++;
                return value > 0.5f ? (value > 0.75 ? digit + "/0" : "0/" + digit) : (value > 0.25f ? digit + "/4" : "4/" + digit);

            case Format.SquareBracketCount: // Return [9] since 9th cell is [8] 
                return "[9]";

            case Format.Ordinal: // return 0th
                return "0th";

            case Format.Hashtag: // #x, return #0
                return "#0";

            case Format.Chinese: // Return simply "Ten"
                return chinese[0] + "";

            default:
                MechanismLog(true, "Recived unknown format: ''{0}''. Using default Coordinate instead", format.ToString());
                return FormatOneZeroDigit(Format.Coordinate);
        }
    }

    bool LeftButtonPressed()
    {
        // Visual and Sound feedback
        LeftArrow.AddInteractionPunch(0.7f);
        moduleScriptReference.audioManager.PlayGameSoundAtTransform(KMSoundOverride.SoundEffect.ButtonPress, transform);

        StartButtonInteractionFeedback(LeftArrow.transform, Axis.Y, -0.003f, 0, .15f);

        if (currentShownCoordinateId != 0)
        {
            PlaySoundAndForget(previousCoordinate);

            currentShownCoordinateId--;
            UpdateCoordinateScreen(coordinatesToShow[currentShownCoordinateId]);
        }

        return false;
    }

    bool RightButtonPressed()
    {
        // Visual and Sound feedback
        RightArrow.AddInteractionPunch(0.7f);
        moduleScriptReference.audioManager.PlayGameSoundAtTransform(KMSoundOverride.SoundEffect.ButtonPress, transform);

        StartButtonInteractionFeedback(RightArrow.transform, Axis.Y, -0.003f, 0, .15f);

        if (currentShownCoordinateId != 9)
        {
            PlaySoundAndForget(nextCoordinate);

            currentShownCoordinateId++;
            UpdateCoordinateScreen(coordinatesToShow[currentShownCoordinateId]);
        }

        return false;
    }


    void UpdateCoordinateScreen(string coordinateString)
    {
        screenText.text = coordinateString;
        progressBarCube.localPosition = new Vector3(Mathf.Lerp(-0.4f, 0.4f, (float)currentShownCoordinateId/9), 0.41f, -0.4f);
    }
}
