using System.Text.RegularExpressions;

namespace AOC2026.Tests;

public partial class Day04Tests : TestBase
{
    protected override void SolvePart1_Sample()
    {
        // Arrange
        var barcodes = get_sample().ToList();
        
        // Act
        var totalInstructionsCount = CountMinimumRequiredInstructions(barcodes);
        
        // Assert
        totalInstructionsCount.ShouldBe(16);
    }

    protected override void SolvePart1_Actual()
    {
        // Arrange
        var barcodes = get_input().ToList();
        
        // Act
        var totalInstructionsCount = CountMinimumRequiredInstructions(barcodes);
        
        // Assert
        totalInstructionsCount.ShouldBe(8135L);
    }

    protected override void SolvePart2_Sample()
    {
        // Arrange
        var barcodes = new List<string> { "rro???g?g?????r???????g???yy?v?o???vb?g???y??v?or????r?o????????r??v?r" };
        
        // Act
        var totalInstructionsCount = CountMinimumRequiredInstructions(barcodes);
        
        // Assert
        totalInstructionsCount.ShouldBe(16);
    }

    protected override void SolvePart2_Actual()
    {
        // Arrange
        var barcodes = get_input().ToList();
        var barcodeNoWhitespace = string.Join("", barcodes);
        
        // Act
        var totalInstructionsCount = CountMinimumRequiredInstructions([barcodeNoWhitespace]);
        
        // Assert
        totalInstructionsCount.ShouldBe(1782L);
    }
    
    long CountMinimumRequiredInstructions(List<string> barcodes)
    {
        var counts = barcodes.Select(GetMinimumRequiredInstructions).ToList();
        return counts.Sum();
    }

    long GetMinimumRequiredInstructions(string barcode)
    {
        var colors = barcode.Where(x => x != '?').Distinct().ToList();
        if (colors.Count <= 1)
            return 1;

        for (var i = colors.Count; i < barcode.Length; i++)
        {
            if (InstructionCountWorks(barcode, i))
            {
                return i;
            }
        }

        return barcode.Length;
    }

    bool InstructionCountWorks(string barcode, int instructionCount)
    {
        var instructions = new char [instructionCount];

        for (var i = 0; i < barcode.Length; i++)
        {
            var color = barcode[i];
            var instructionIndex = i % instructionCount;

            if (color == '?')
            {
                continue;
            }

            if (instructions[instructionIndex] == default) // set the barcode slot to the first non-wildcard
            {
                instructions[instructionIndex] = color;
            }
            else if (instructions[instructionIndex] != color) // repeating the instructions puts different colors in the barcode index
            {
                return false;
            }
        }
        
        return true;
    }
}
