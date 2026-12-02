using AOC.Shared;

// Initialize distance lookup table for waypoints
var distanceLookup = new int[255][];
for (int i = 0; i < Data.Waypoints.Length; i++)
{
    char waypoint = Data.Waypoints[i];
    int[] lookup = distanceLookup[waypoint] = new int[255];

    for (int j = 0; j < Data.Waypoints.Length; j++)
    {
        char otherWaypoint = Data.Waypoints[j];
        int distance = (j - i + Data.Waypoints.Length) % Data.Waypoints.Length;
        if (distance == 0) // Same waypoint
            distance = Data.Waypoints.Length;
        lookup[otherWaypoint] = distance;
    }
}

// Read the input program
ReadOnlySpan<char> program = Input.GetEmbeddedResourceAsString("input.txt").Trim().AsSpan();
char currentWaypoint = 'r';
int totalDistance = 0;

// Walk over waypoints
foreach (char nextWaypoint in program)
{
    int distance = distanceLookup[currentWaypoint][nextWaypoint];
    totalDistance += distance;
    currentWaypoint = nextWaypoint;
}

Console.WriteLine($"Total distance: {totalDistance}");

// Part 2: we can rearrange the waypoints simply in the order: r -> v -> b -> g -> y -> o

var rearrangementKey = new int[255];
rearrangementKey['r'] = 0;
rearrangementKey['v'] = 1;
rearrangementKey['b'] = 2;
rearrangementKey['g'] = 3;
rearrangementKey['y'] = 4;
rearrangementKey['o'] = 5;

ReadOnlySpan<char> rearrangedProgram = program.ToArray().OrderBy(c => rearrangementKey[c]).ToArray();
currentWaypoint = 'r';
totalDistance = 0;

foreach (char nextWaypoint in rearrangedProgram)
{
    int distance = distanceLookup[currentWaypoint][nextWaypoint];
    totalDistance += distance;
    currentWaypoint = nextWaypoint;
}

Console.WriteLine($"Rearranged distance: {totalDistance}");

static class Data
{
    internal static ReadOnlySpan<char> Waypoints => ['r', 'o', 'y', 'g', 'b', 'v'];
}
