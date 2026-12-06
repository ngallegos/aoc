using AOC.Helpers;

namespace AOC2026.Tests;

public class Day03Tests : TestBase
{
    protected override void SolvePart1_Sample()
    {
        // Arrange
        var lines = get_sample().ToList();
        
        // Act
        var squares = FindSquares(lines);
        
        // Assert
        squares.Count.ShouldBe(5);
    }

    protected override void SolvePart1_Actual()
    {
        // Arrange
        var lines = get_input().ToList();
        
        // Act
        var squares = FindSquares(lines);
        
        // Assert
        squares.Count.ShouldBe(380);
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

    List<(Edge, Edge)> FindSquares(List<string> lines)
    {
        var squares = new List<(Edge, Edge)>();
        var potentialSquares = new List<Edge>();
        var lineNumber = 0;

        foreach (var line in lines)
        {
            var edges = GetEdges(line, lineNumber);

            foreach (var edge in edges)
            {
                var squareEdges = potentialSquares.Where(x => edge.FormsSquareWith(x)).ToList();
                foreach (var squareEdge in squareEdges)
                {
                    squares.Add((squareEdge, edge));
                    potentialSquares.Remove(squareEdge);
                }
            }
            
            potentialSquares.AddRange(edges);
            lineNumber++;
        }
        
        return squares;
    }

    List<Edge> GetEdges(string line, int lineNumber)
    {
        var edges = new List<Edge>();

        for (var i = 0; i < line.Length; i++)
        {
            if (line[i] == '#')
            {
                for (var j = i + 1; j < line.Length; j++)
                {
                    if (line[j] == '#')
                    {
                        edges.Add(new Edge(new Coordinate(i, lineNumber), new Coordinate(j, lineNumber)));
                    }
                }
            }
        }
        
        return edges;
    }
    
    record Edge(Coordinate C1, Coordinate C2)
    {
        public virtual bool Equals(Edge? other)
        {
            return C1.Equals(other?.C1) && C2.Equals(other?.C2) || (C1.Equals(other?.C2) && C2.Equals(other?.C1));
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(C1, C2);
        }
        
        public bool FormsSquareWith(Edge other)
        {
            var distances = new[]
            {
                C1.DistanceTo(C2),
                C1.DistanceTo(other.C1),
                C1.DistanceTo(other.C2),
                C2.DistanceTo(other.C1),
                C2.DistanceTo(other.C2),
                other.C1.DistanceTo(other.C2),
            };
            
            distances.Sort(); // diagonals will be longest

            // The first four distances should be equal, then the last two (diagonals) should be equal
            return distances[0] == distances[1] 
                   &&  distances[1] == distances[2]
                   && distances[2] == distances[3]
                   && distances[4] == distances[5];
            
        }
    }
}
