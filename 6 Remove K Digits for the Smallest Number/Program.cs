using System.Linq;
using System.Text;

var tests = new (string number, int k, string expected)[]
{
    // Examples
    ("1432219", 3, "1219"),
    ("10200", 1, "200"),
    ("10", 2, "0"),

    // Edge cases
    ("7",0,"7"),
    ("7", 1,"0"),
    ("12345", 2, "123"),
    ("54321", 2, "321"),
    ("1111", 2, "11"),
    ("1000", 1, "0"),
    ("112", 1, "11"),
    ("1212", 1, "112"),

};

foreach (var (number, k, expected) in tests)
{
    try
    {
        string actual = RemoveDigitsForSmallestNumber(number, k);
        string status = actual == expected ? "PASS" : "FAIL";
        Console.WriteLine(
            $"{status}: number=\"{number}\", k={k} -> expected \"{expected}\", got \"{actual}\"");
    }
    catch (Exception ex)
    {
        Console.WriteLine(
     $"ERROR: number=\"{number}\", k={k} -> {ex.GetType().Name}: {ex.Message}");
    }
}


string RemoveDigitsForSmallestNumber(string number, int k)
{
    // Handle empty inputs
    if (number == "")
        return "0";

    Stack<char> newNumber = new Stack<char>();

    foreach (char digit in number)
    {
        // While there are still removals available, remove digits larger than current one
        // Increment k down after each removal to keep track of remaining available removals
        while (k > 0 && newNumber.Count > 0 && digit < newNumber.Peek())
        {
            newNumber.Pop();
            k--;
        }
        // Push current digit to stack once larger ones have been removed (or all removals have been used up)
        newNumber.Push(digit);

    }

    // Once the whole number has been checked, use remaining removals to remove rightmost digit(s)
    {
        while (k > 0)
        {
            newNumber.Pop();
            k--;
        }
    }

    // Stack will have digits above the digit to their left, so reverse it to restore the original order of digits
    char[] remainingDigits = newNumber.ToArray();
    Array.Reverse(remainingDigits);

    // Remove leading 0s
    string output = new string(remainingDigits).TrimStart('0');
    // Return 0 if output is empty (meaning the stack contained only 0s)
    if (output == "")
        return "0";
    return output;
}