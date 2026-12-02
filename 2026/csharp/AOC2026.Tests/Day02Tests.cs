using System.Text;

namespace AOC2026.Tests;

public class Day02Tests : TestBase
{
    protected override void SolvePart1_Sample()
    {
        // Arrange
        var program = get_sample().ToList()[0];
        
        // Act
        var totalDistance = CalculateTotalDistance("r" + program);
        
        // Assert
        totalDistance.ShouldBe(16);
    }

    protected override void SolvePart1_Actual()
    {
        // Arrange
        var program = get_input().ToList()[0];
        
        // Act
        var totalDistance = CalculateTotalDistance("r" + program);
        
        // Assert
        totalDistance.ShouldBe(3559L);
    }

    protected override void SolvePart2_Sample()
    {
        // Arrange
        var program = Rearrange(get_sample().ToList()[1]);
        
        // Act
        var totalDistance = CalculateTotalDistance("r" + program);
        
        // Assert
        totalDistance.ShouldBe(32);
    }

    protected override void SolvePart2_Actual()
    {
        // Arrange
        var program = Rearrange(get_input().ToList()[0]);
        
        // Act
        var totalDistance = CalculateTotalDistance("r" + program);
        
        // Assert
        totalDistance.ShouldBe(5833L);
    }
    
    static Dictionary<char, int> WaypointMap = new()
    {
        { 'r', 0 },
        { 'o', 1 },
        { 'y', 2 },
        { 'g', 3 },
        { 'b', 4 },
        { 'v', 5 }
    };
    
    long CalculateTotalDistance(string program)
    {
        var waypoints = program.ToCharArray();
        var distance = 0L;
        for (var i = 0; i < waypoints.Length - 1; i++)
        {
            var current = waypoints[i];
            var next = waypoints[i + 1];
            distance += DistanceBetweenColors(current, next);
            //Console.WriteLine($"Distance from {current} to {next}: {DistanceBetweenColors(current, next)}");
        }
        
        return distance;
    }

    int DistanceBetweenColors(char current, char next)
    {
        var dist = WaypointMap[next] - WaypointMap[current];
        if (dist <= 0)
        {
            dist += 6;
        }

        return dist;
    }

    string Rearrange(string program)
    {
        // For transitions between repeating waypoint colors, r -> v is longest, then v -> b, and so on...
        var longestOrder = new[] { 'r', 'v', 'b', 'g', 'y', 'o' };
        var waypoints = program.ToCharArray();
        var waypointCounts = waypoints.GroupBy(w => w)
            .ToDictionary(w => w.Key, w => w.Count());

        var sb = new StringBuilder();
        foreach (var t in longestOrder)
        {
            if (waypointCounts.TryGetValue(t, out var count))
            {
                sb.Append(t, count);
            }
        }
        return sb.ToString();
    }
}
