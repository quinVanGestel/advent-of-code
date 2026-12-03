using System.Numerics;

int _amountOfSquares = amountOfSquares(File.ReadAllLines("PracticeInput.txt"));
Console.WriteLine(_amountOfSquares.ToString());


int amountOfSquares(string[] inputLines)
{
    Console.WriteLine(" inputLines.Length" + inputLines.Length);
    int squaresFoundSoFar = 0;

    for (int y = 0; y < inputLines.Length; y++)
    {
        Console.Write("\n");

        for (int x = 0; x < inputLines[y].Length - 1; x++)  // Check the row. The -1 is to discard the last item in the row (it won't have any trees further in the row anyway)
        {
            char currentChar = inputLines[y][x];
            Console.Write(currentChar);

            if (!isTree(currentChar))
            {
                continue;
            }
            int distanceToWestEnd = inputLines[y].Length - x;
            int distanceToSouthEnd = inputLines[y].Length - y;
            int distanceToClosestEnd = lowestInt(distanceToWestEnd, distanceToSouthEnd);

            for (int offset = 1; offset < distanceToClosestEnd; offset++)
            {
                if (!isTree(inputLines[y][x + offset])) // Check West
                {
                    continue;
                }

                if (!isTree(inputLines[y + offset][x])) // Check South
                {
                    continue;
                }

                if (!isTree(inputLines[y + offset][x + offset]))    // Check SouthWest
                {
                    continue;
                }
                squaresFoundSoFar++;

            }

        }
    }

    return squaresFoundSoFar;
}

int lowestInt(int first, int second)
{
    if (second < first) // Having the first return when they're equal is prettier :)
    {
        return second;
    }
    return first;
}

bool isTree(char possibleTree)
{
    return (possibleTree == '#');
}

