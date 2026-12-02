//roygbv

DistanceCalculator instance = new();
Console.WriteLine(instance.DistanceRobotWillMove().ToString());

public enum Waypoint
{
    Red, Orange, Yellow, Green, Blue, Violet
}

public class DistanceCalculator
{
    private Robot robot = new();

    public int DistanceRobotWillMove()
    {
        string inputString = File.ReadAllText("Input.txt");
        Waypoint[] inputWaypoints = new Waypoint[inputString.Length];
        for (int i = 0; i < inputWaypoints.Length; i++)
        {
            inputWaypoints[i] = getWaypointFromChar(inputString[i]);
            // robot.MoveTo(inputWaypoints[i]);
        }
        return robot.largestDistancePossible(inputWaypoints);
    }

    private Waypoint getWaypointFromChar(char character)
    {
        switch (character)
        {
            case 'r': return Waypoint.Red;
            case 'o': return Waypoint.Orange;
            case 'y': return Waypoint.Yellow;
            case 'g': return Waypoint.Green;
            case 'b': return Waypoint.Blue;
            case 'v': return Waypoint.Violet;
        }
        throw new Exception("The given character is not r, o, y, g, b, or v.");
    }

}



public class Robot
{

    public int largestDistancePossible(Waypoint[] waypoints)
    {
        int distanceMoved=0;
        Waypoint currentPosition = Waypoint.Red;

        List<Waypoint> waypointsList = waypoints.ToList();

        while (waypointsList.Count > 0)
        {

            int largestDistanceIndex = 0;
            int largestDistanceSoFar = distanceTo(currentPosition, waypointsList[largestDistanceIndex]);

            for (int i = 0; i < waypointsList.Count; i++)
            {
                int distanceToWaypoint = distanceTo(currentPosition, waypointsList[i]);
                if (distanceToWaypoint <= largestDistanceSoFar)
                {
                    continue;
                }

                largestDistanceSoFar = distanceToWaypoint;
                largestDistanceIndex = i;

                if (largestDistanceSoFar == 6)   // A hacky way to save performance a lil without much effort
                {
                    break;
                }
            }

            distanceMoved += largestDistanceSoFar;
            currentPosition = waypointsList[largestDistanceIndex];
            waypointsList.RemoveAt(largestDistanceIndex);
        }
        return distanceMoved;
    }

    private int distanceTo(Waypoint position, Waypoint destination)
    {
        int distanceMoved =0;

        // Console.Write("Pos: " + position.ToString() + ", Des: " + waypoint.ToString() + " ");

        position = stepForward(position);
        distanceMoved++;
        while (position != destination)
        {
            position = stepForward(position);
            distanceMoved++;
        }
        return distanceMoved;
        // Console.Write("Finish. Pos: " + currentPosition.ToString() + " Dis: " + distanceMoved.ToString() + "\n");
    }

    private Waypoint stepForward(Waypoint currentPosition)
    {
        if (currentPosition == Waypoint.Violet)
        {
            // Console.Write("Pos: " + currentPosition.ToString());
            return Waypoint.Red;
        }

        return currentPosition + 1;
        // Console.Write("Pos: " + currentPosition.ToString());
    }
}
