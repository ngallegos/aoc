namespace AOC2026.Tests;

public class Day01Tests : TestBase
{
    protected override void SolvePart1_Sample()
    {
        // Arrange
        var ids = get_sample(Int64.Parse).ToList();
        
        // Act
        var grouped = ids.GroupBy(x => x).ToDictionary(x => x.Key, x => x.Count());
        var top3 = grouped.OrderByDescending(x => x.Value).Take(3);
        var top3Product = top3.Select(x => x.Key).Aggregate((x, y) => x * y);
        
        // Assert
        top3Product.ShouldBe(186276);
    }

    protected override void SolvePart1_Actual()
    {
        // Arrange
        var ids = get_input(Int64.Parse).ToList();
        
        // Act
        var grouped = ids.GroupBy(x => x).ToDictionary(x => x.Key, x => x.Count());
        var top3 = grouped.OrderByDescending(x => x.Value).Take(3);
        var top3Product = top3.Select(x => x.Key).Aggregate((x, y) => x * y);
        
        // Assert
        top3Product.ShouldBe(30132480);
    }

    protected override void SolvePart2_Sample()
    {
        // Arrange
        var ids = get_sample(Int64.Parse).ToList();
        
        // Act
        var grouped = ids.GroupBy(x => x).ToDictionary(x => x.Key, x => x.Count());
        var bottom3 = grouped.OrderBy(x => x.Value).Take(3);
        var bottom3Product = bottom3.Select(x => x.Key).Aggregate((x, y) => x * y);
        
        // Assert
        bottom3Product.ShouldBe(193050);
    }

    protected override void SolvePart2_Actual()
    {
        // Arrange
        var ids = get_input(Int64.Parse).ToList();
        
        // Act
        var grouped = ids.GroupBy(x => x).ToDictionary(x => x.Key, x => x.Count());
        var bottom3 = grouped.OrderBy(x => x.Value).Take(3);
        var bottom3Product = bottom3.Select(x => x.Key).Aggregate((x, y) => x * y);
        
        // Assert
        bottom3Product.ShouldBe(13971330);
    }
}
