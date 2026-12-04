int _lowestTotalInstructions = lowestTotalInstructions(File.ReadAllLines("PracticeInput.txt"));
Console.WriteLine(_lowestTotalInstructions.ToString());


int lowestTotalInstructions(string[] barcodesToRepair)
{
    int instructionAmount = -1;
    foreach (string barcode in barcodesToRepair)
    {
        instructionAmount += lowestAmountOfInstructions(barcode);
        Console.WriteLine("\n");
    }
    return instructionAmount;
}

char[] getUniqueCharsInString(string stringToDissect, char trumpChar = '?', char trumpCharDefaultOverride = 'r')
{
    List<char> uniqueChars = new();
    // Console.WriteLine(stringToDissect);
    foreach (char character in stringToDissect.ToCharArray())
    {
        if (itemIsInList(character, uniqueChars))
        {
            continue;
        }

        uniqueChars.Add(character);
    }

    // Console.WriteLine(charListToString(uniqueChars));

    for (int i = 0; i < uniqueChars.Count; i++) // Remove trumpColour if there's others, else replace it with default override
    {

        if (uniqueChars[i] != trumpChar)
        {
            continue;
        }

        if (uniqueChars.Count == 1)
        {
            uniqueChars[i] = trumpCharDefaultOverride;
            continue;
        }

        uniqueChars.Remove(trumpChar);

    }

    // Console.WriteLine(charListToString(uniqueChars));

    return uniqueChars.ToArray();
}

// bool isHomogenousList<T>(List<T> list) where T : IEquatable
// {
//     foreach (T item in list)
//     {
//         if (!item.Equals(list[0]))  // If the item is different than the rest
//         {
//             return false;
//         }
//     }
//     return true;    // Putting the true at the end means that an empty list is considered homogenous.
// }

string charListToString(List<char> charList)
{
    return new string(charList.ToArray());
}

bool itemIsInList<T>(T item, List<T> list)
{
    foreach (T listItem in list)
    {
        if (item.Equals(listItem))
        {
            return true;
        }
    }

    return false;
}
