using AOC.Helpers;

namespace AOC2026.Tests;

public class Day03Tests : TestBase
{
    protected override void SolvePart1_Sample()
    {
        // Arrange
        var lines = get_sample().ToList();
        
        // Act
        var squares = CountSquares(lines);
        
        // Assert
        squares.ShouldBe(5);
    }

    protected override void SolvePart1_Actual()
    {
        // Arrange
        var lines = get_input().ToList();
        
        // Act
        var squares = CountSquares(lines);
        
        // Assert
        squares.ShouldBe(380);
    }

    [Ignore("Not attempted yet")]
    protected override void SolvePart2_Sample()
    {
        // Arrange
        var _ = get_sample().ToList();
        
        // Act
        
        // Assert
        throw new System.NotImplementedException();
    }

    [Ignore("Not attempted yet")]
    protected override void SolvePart2_Actual()
    {
        // Arrange
        var _ = get_input().ToList();
        
        // Act
        
        // Assert
        throw new System.NotImplementedException();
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

    static int CountSquares(List<string> lines)
    {
        var trees = LocateTrees(lines);

        var count = 0;
        foreach (var topLeft in trees)
        {
            foreach (var topRight in trees)
            {
                if (topRight.Y != topLeft.Y 
                    || topRight.X <= topLeft.X) // don't count the same tree or trees to the "left" because that would just be the reverse
                    continue;

                var size = topRight.X - topLeft.X;
                var down = (0, size);
                
                // If there are trees in both the potential square corers "down" from the current edge, its a square
                if (trees.Contains(topLeft + down) && trees.Contains(topRight + down))
                {
                    count++;
                }
            }
        }

        return count;
    }
}
