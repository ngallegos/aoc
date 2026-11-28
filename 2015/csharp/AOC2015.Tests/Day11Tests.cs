namespace AOC2015.Tests;

public class Day11Tests : TestBase
{
    protected override void SolvePart1_Sample()
    {
        // Arrange
        var passwords = get_sample().ToList();
        var abcdefgh = passwords[0];
        var ghijklmn = passwords[1];
        
        // Act
        var abcdefghNext = FindNextPassword(abcdefgh);
        var ghijklmnNext = FindNextPassword(ghijklmn);
        
        // Assert
        abcdefghNext.ShouldBe("abcdffaa");
        ghijklmnNext.ShouldBe("ghjaabcc");
    }

    [Ignore("Not attempted yet")]
    protected override void SolvePart1_Actual()
    {
        // Arrange
        var _ = get_input().ToList();
        
        // Act
        
        // Assert
        throw new System.NotImplementedException();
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

    [TestCase("hijklmmn", false)]
    [TestCase("abbceffg", false)]
    [TestCase("abbcegjk", false)]
    [TestCase("abcdffaa", true)]
    [TestCase("ghjaabcc", true)]
    public void IsValidPassword_Validates(string password, bool expected)
    {
        // Arrange
        var charPW = password.ToCharArray();
        
        // Act
        var valid = IsValidPassword(charPW);

        // Assert
        valid.ShouldBe(expected);
    }

    [TestCase("abcdefgh", "abcdefgj")]
    [TestCase("abcdefgo", "abcdefgp")]
    [TestCase("abcdefgl", "abcdefgm")]
    [TestCase("abcdefgz", "abcdefha")]
    [TestCase("yzzzzzzz", "zaaaaaaa")]
    [TestCase("zzzzzzzz", "aaaaaaaa")]
    public void NextPassword_GetsNextPossibility(string password, string expected)
    {
        // Arrange
        var charPW = password.ToCharArray();
        
        // Act
        var next = new string(NextPassword(charPW));
        
        // Assert
        next.ShouldBe(expected);
    }
    
    private string FindNextPassword(string password)
    {
        var next = NextPassword(password.ToCharArray(), true);
        while (!IsValidPassword(next))
        {
            next = NextPassword(next);
        }

        return new string(next);
    }

    static bool IsValidPassword(char[] password)
    {
        bool increasingStraightFound = false;

        var firstPairFound = false;
        var secondPairFound = false;
        var firstPair = new char[2] { password[0], (char)0 };
        var secondPair = new char[2] { (char)0, (char)0 };
        var incStraight = new char[3] { password[0], (char)0, (char)0 };
        
        for (var i = 1; i < password.Length; i++)
        {
            if (!firstPairFound) firstPair[i % 2] = password[i];
            secondPair[i % 2] = password[i];
            incStraight[i % 3] = password[i];
            if (!firstPairFound && firstPair[0] == firstPair[1])
            {
                firstPairFound = true;
            }
            else if (firstPairFound && secondPair[0] == secondPair[1] && firstPair[0] != secondPair[0])
            {
                secondPairFound = true;
            }

            if (i > 1 && NextValidChar(incStraight[0]) == incStraight[1] && NextValidChar(incStraight[1]) == incStraight[2])
            {
                increasingStraightFound = true;
            }
        }

        return firstPairFound && secondPairFound && increasingStraightFound;
    }
    
    static char[] InvalidChars = ['i', 'o', 'l'];

    static char[] NextPassword(char[] password, bool firstScan = false)
    {
        if (firstScan)
        {
            for (var i = 0; i < password.Length; i++)
            {
                if (InvalidChars.Contains(password[i]))
                {
                    password[i] = NextValidChar(password[i]);
                    for (var j = i + 1; j < password.Length; j++)
                    {
                        password[j] = 'a';
                    }

                    break;
                }
            }
        }
        
        for (var i = password.Length - 1; i >= 0; i--)
        {
            password[i] = NextValidChar(password[i]);
            if (password[i] != 'a')
                break;
        }
        return password;
    }
    static char NextValidChar(char c)
    {
        var next = (char)((c - 'a' + 1) % 26 + 'a');
        if (InvalidChars.Contains(next))
        {
            return NextValidChar(next);
        }

        return next;
    }
}
