using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class BamExtensions  {


    // Helper Data that can be used
    public static string[] alphabet = new string[26] { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z" };
    public static string[] hexadecimal = new string[16] { "0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "A", "B", "C", "D", "E", "F" };
    public static string[] numbersAsBinary = new string[32] { "00000", "00001", "00010", "00011", "00100", "00101", "00110", "00111", "01000", "01001", "01010", "01011", "01100", "01101", "01110", "01111", "10000", "10001", "10010", "10011", "10100", "10101", "10110", "10111", "11000", "11001", "11010", "11011", "11100", "11101", "11110", "11111" };

    public static string numbers = "0123456789";
    public static string oddLetters = "ACEGIKMOQSUWY";
    public static string evenLetters = "BDFHJLNPRTVXZ";


    // Digital Root is apparently exactly equivalent to taking the %9 of the number!!
    // But be careful to return a 9 if you get a 0 (18 digital root is 9, not 0)
    // Also be careful because Digital Root of 0 is 0, which is the only number it's true for
    // This specific code was given to me by Blan! Thanks Blan!
    public static int DigitalRoot(int number)
	{
		number -= 1;
		number = number % 9;
		return number + 1;
	}

    public static int Modulo(int number1, int number2)
    {
        if (number2 == 0) {  return number1; }

        return number1 % number2;
    }

    /// <summary> Converts a character into an Int. For String, try int.Parse(string) </summary>
    public static int CharToInt(char _char)
    {
        // Converting a char to an int apparently requires you to subtract a char that happens to represent a number
        // Not add since that concatenates, specifically subtract
        return _char - '0';
    }


    /// <summary> Gets a Row (topmost = 0) from a cell index and the number of elements in a row of the grid </summary>
    public static int GetRowFromCellIndex(int cellIndex, int rowSize) { return cellIndex / rowSize; }

    /// <summary> Gets a Column (leftmost = 0) from a cell index and the number of elements in a row of the grid </summary>
    public static int GetColumnFromCellIndex(int cellIndex, int rowSize) { return cellIndex % rowSize; }

    /// <summary> Gets a coordinate (format A1) from a cell index and the number of elements in a row of the grid </summary>
    public static string GetCoordinateFromCellIndex(int cellIndex, int rowSize)
    {
        string _coordinate = "";
        _coordinate += alphabet[GetColumnFromCellIndex(cellIndex, rowSize)];
        _coordinate += (GetRowFromCellIndex(cellIndex, rowSize) + 1).ToString();

        return _coordinate;
    }
}
