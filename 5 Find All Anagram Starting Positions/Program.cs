using System.Linq;

var tests = new (string text, string pattern, int[] expected)[]
{
    // Examples
    ("cbaebabacd", "abc", [0,6]),
    ("abab", "ab", [0,1,2]),
    ("baaac", "aac", [2]),

    // Edge cases
    ("","a",[]),
    ("ab","abc",[]),
    ("a","a",[0]),
    ("a","b",[]),
    ("aaaa","aa",[0,1,2]),
    ("abb","aab",[]),
    ("abc","cba",[0]),
    ("zzab","ab",[2]),

};

foreach (var (text, pattern, expected) in tests)
{
    try
    {
        int[] actual = FindAnagramStarts(text, pattern);
        string status = actual.SequenceEqual(expected) ? "PASS" : "FAIL";
        Console.WriteLine($"{status}: text=[{string.Join(", ", text)}], pattern=[{string.Join(", ", pattern)}] -> expected {string.Join(", ", expected)}, got {string.Join(", ", actual)}");

    }
    catch (Exception ex)
    {
        Console.WriteLine($"ERROR:text=[{string.Join(", ", text)}], pattern=[{string.Join(", ", pattern)}] -> expected {string.Join(", ", expected)}, threw {ex.GetType().Name}: {ex.Message}");

    }
}


int[] FindAnagramStarts(string text, string pattern)
{
    // Handle edge cases
    if (text == "" || pattern.Length > text.Length)
        return [];

    // Initialize output
    List<int> output = new List<int>();

    // Initialize window parameters; window size is equal to length of pattern
    int leftBound = 0;
    int rightBound = pattern.Length - 1;

    // Create array of letter values in pattern for each window to be compared to
    int[] patternCounts = new int[26];
    foreach (char c in pattern)
    {
        int patternLetterIndex = c - 'a';
        patternCounts[patternLetterIndex]++;
    }

    // Initialize array of letter values in window text; can be initialized outside of while loop since only two values will be changed per iteration
    int[] windowCounts = new int[26];
    // Pre-populate with first window so that only two values need to be changed each iteration of while loop
    for (int i = 0; i < pattern.Length; i++)
    {
        int windowLetterIndex = text[i] - 'a';
        windowCounts[windowLetterIndex]++;
    }


    while (rightBound < text.Length)
    {
        // If window text is a valid anagram, add its starting index to output and move window to the right
        if (windowCounts.SequenceEqual(patternCounts)) {
            output.Add(leftBound);
        }
        // Shift window one to the right, removing old leftmost character and adding new rightmost character
        windowCounts[text[leftBound] - 'a']--;
        leftBound++;
        rightBound++;
        if (rightBound < text.Length)
            windowCounts[text[rightBound] - 'a']++;
    }
    return output.ToArray();
}