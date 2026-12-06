using AOC.Helpers;

namespace AOC2026.Tests;

public class Day03Tests : TestBase
{
    protected override void SolvePart1_Sample()
    {
        // Arrange
        var lines = get_sample().ToList();
        
        // Act
        var squares = CountSquares(lines, includeRotated: false);
        
        // Assert
        squares.ShouldBe(5);
    }

    protected override void SolvePart1_Actual()
    {
        // Arrange
        var lines = get_input().ToList();
        
        // Act
        var squares = CountSquares(lines, includeRotated: false);
        
        // Assert
        squares.ShouldBe(380);
    }

    protected override void SolvePart2_Sample()
    {
        // Arrange
        var lines = get_sample().ToList();
        
        // Act
        var squares = CountSquares(lines, includeRotated: true);
        
        // Assert
        squares.ShouldBe(6);
    }

    protected override void SolvePart2_Actual()
    {
        // Arrange
        var lines = get_input().ToList();
        
        // Act
        var squares = CountSquares(lines, includeRotated: true);
        
        // Assert
        squares.ShouldBe(1980);
    }

    static HashSet<Coordinate> LocateTrees(List<string> lines)
    {
        var trees = new HashSet<Coordinate>();
        for (var y = 0; y < lines.Count; y++)
        {
            for (var x = 0; x < lines[y].Length; x++)
            {
                if (lines[y][x] == '#')
                {
                    trees.Add(new Coordinate(x, y));
                }
            }
        }

        return trees;
    }

    static int CountSquares(List<string> lines, bool includeRotated)
    {
        var trees = LocateTrees(lines);

        var count = 0;
        foreach (var topLeft in trees)
        {
            foreach (var topRight in trees)
            {
                var dx = topRight.X - topLeft.X;
                var dy = topRight.Y - topLeft.Y;

                // Without this, we end up finding the same square 4 times
                // (-dx, dy), (-dx, -dy), and (dx, -dy)
                if (dx <= 0 || dy < 0) continue;

                var isRotated = dy == 0;
                if (!includeRotated && !isRotated) continue;

                // "down" is a quarter turn of the edge, even if it's rotated
                var down = (-dy, dx);

                // If there are trees in both the potential square corners "down" from the current edge, it's a square
                if (trees.Contains(topLeft + down) && trees.Contains(topRight + down))
                {
                    count++;
                }
            }
        }

        return count;
    }
}
