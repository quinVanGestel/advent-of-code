IdCounter idCounter = new();
// int amount = 3;
int[] lowestIds = idCounter.findLowestIds(3);
foreach (int id in lowestIds)
{
    Console.WriteLine(id);
}



public static class Settings
{
    public static string[] InputRaw = File.ReadAllLines("Input.txt");
}

public class IdCounter
{
    // private int[] _intArray = convertToInt(Settings.InputRaw);
    // private Dictionary<int, int> dictionary = new(_intArray.Length);
    public int[] findLowestIds(int amount)
    {
        Dictionary<int, int> dict = convertToDict(convertToInt(Settings.InputRaw));
        int[] highestIds = new int[amount];

        for (int i = 0; i < highestIds.Length; i++)
        {
            highestIds[i] = lowestPair(dict).Key;
            dict.Remove(highestIds[i]);
        }
        return highestIds;
    }

    private int[] convertToInt(string[] inputRaw)
    {
        int[] intArray = new int[inputRaw.Length];
        for (int i = 0; i < inputRaw.Length; i++)
        {
            intArray[i] = int.Parse(inputRaw[i]);
        }
        return intArray;
    }

    private Dictionary<int, int> convertToDict(int[] intArray)
    {
        Dictionary<int, int> dict = new();
        for (int i = 0; i < intArray.Length; i++)
        {
            int id = intArray[i];
            // Console.WriteLine("Fetching the count of id " + id);
            // Console.Write(dict[intArray[i]]);
            int oldValue;
            if (!dict.TryGetValue(id, out oldValue))
            {
                oldValue = 0;
            }

            dict[id] = oldValue + 1;
            // Console.WriteLine("There are " + dict[id] + " of id " + id);
        }
        return dict;
    }

    private KeyValuePair<int, int> lowestPair(Dictionary<int, int> dict)
    {
        KeyValuePair<int, int> lowestPairSoFar = dict.First();
        foreach (KeyValuePair<int, int> pair in dict)
        {
            if (pair.Value < lowestPairSoFar.Value)
            {
                lowestPairSoFar = pair;
            }
        }
        return lowestPairSoFar;
    }

}
