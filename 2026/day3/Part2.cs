using System.Numerics;

int _amountOfSquares = amountOfSquares(File.ReadAllLines("Input.txt"));
Console.WriteLine(_amountOfSquares.ToString());


int amountOfSquares(string[] inputLines)
{
    // Console.WriteLine(" inputLines.Length" + inputLines.Length);
    int squaresFoundSoFar = 0;

    for (int y = 0; y < inputLines.Length; y++)
    {
        // Console.Write("\n");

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
            // int distanceToClosestEnd = lowestInt(distanceToWestEnd, distanceToSouthEnd);

            // Console.Write("\n" + "y:        " + y + " x:        " + x);
            for (int yOffset = 0; yOffset < distanceToSouthEnd; yOffset++)
            {
                for (int xOffset = 1; xOffset < distanceToWestEnd; xOffset++)
                {
                    // Console.Write("\n" + "yOffset:  " + yOffset + " xOffset:  " + xOffset);
                    // Console.Write("\n" + "yTotal:   " + (y + yOffset) + " xTotal:   " + (x + xOffset));

                    // bool goingBackward = yOffset == 0 && xOffset < x;   // Don't wanna redo anything!
                    // if (goingBackward)
                    // {
                    //     continue;
                    // }

                    // bool tooMuchRotation = uhhh
                    // if (tooMuchRotation)
                    // {
                    //     continue;
                    // }

                    Coordinates2D west = new(x + xOffset, y + yOffset);
                    // Console.Write(" west " + west.ToString());
                    if (isOutOfBounds(inputLines, west.Y) || isOutOfBounds(inputLines[west.Y].ToCharArray(), west.X))
                    {
                        continue;
                    }
                    // Console.Write(" is in bounds ");
                    if (!isTree(inputLines[west.Y][west.X]))
                    {
                        continue;
                    }
                    // Console.Write(" and a tree");

                    Coordinates2D south = new(x - yOffset, y + xOffset);
                    // Console.Write(" south " + south.ToString());
                    if (isOutOfBounds(inputLines, south.Y) || isOutOfBounds(inputLines[south.Y].ToCharArray(), south.X))
                    {
                        continue;
                    }
                    // Console.Write(" is in bounds ");
                    if (!isTree(inputLines[south.Y][south.X]))
                    {
                        continue;
                    }
                    // Console.Write(" and a tree");

                    Coordinates2D southWest = new(x - yOffset + xOffset, y + yOffset + xOffset);
                    // Console.Write(" southWest " + southWest.ToString());
                    if (isOutOfBounds(inputLines, southWest.Y) || isOutOfBounds(inputLines[southWest.Y].ToCharArray(), southWest.X))
                    {
                        continue;
                    }
                    // Console.Write(" is in bounds ");
                    if (!isTree(inputLines[southWest.Y][southWest.X]))
                    {
                        continue;
                    }
                    // Console.Write(" and a tree");

                    squaresFoundSoFar++;

                }
            }
        }
        Console.WriteLine(inputLines[y][inputLines[y].Length - 1]);

    }

    return squaresFoundSoFar;
}

// int lowestInt(int first, int second)
// {
//     if (second < first) // Having the first return when they're equal is prettier :)
//     {
//         return second;
//     }
//     return first;
// }

bool isTree(char possibleTree)
{
    return possibleTree == '#';
}

bool isOutOfBounds<T>(T[] array, int index)
{
    return index < 0 || index >= array.Length;
}

struct Coordinates2D
{
    public Coordinates2D(int x, int y)
    {
        X = x;
        Y = y;
    }
    public int X;
    public int Y;

    public override string ToString()
    {
        return "(x:" + X.ToString() + "y:" + Y.ToString() + ")";
    }
}
