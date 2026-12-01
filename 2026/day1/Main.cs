IdCounter idCounter = new();

Console.Write(idCounter.dictionaryThingie(idCounter.convertToInt(Settings.InputRaw)));


public static class Settings
{
    public static string[] InputRaw = File.ReadAllLines("PracticeInput.txt");
}

public class IdCounter
{
    // private int[] _intArray = convertToInt(Settings.InputRaw);
    // private Dictionary<int, int> dictionary = new(_intArray.Length);

    public int[] convertToInt(string[] inputRaw)
    {
        int[] intArray = new int[inputRaw.Length];
        for (int i = 0; i < inputRaw.Length; i++)
        {
            intArray[i] = int.Parse(inputRaw[i]);
        }
    }

    public Dictionary<int, int> dictionaryThingie(int[] intArray)
    {
        Dictionary<int, int> dict = new();
        for (int i = 0; i < intArray; i++)
        {
            dict[intArray[i]]++;
        }
    }

}
