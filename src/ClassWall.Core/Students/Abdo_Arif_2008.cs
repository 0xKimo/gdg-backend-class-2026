// ============================================================================
//  YOUR FILE. Copy this file, do not edit the template itself.
//
//  1. Copy it to  Students/<YourGitHubUsername>.cs   (capital first letter, hyphen -> underscore)
//       example: username "ada-l"  ->  Students/Ada_l.cs   (digit first? put a U in front: U9lives.cs)
//  2. Change the class name below from  _Template  to the same name as your file (without .cs).
//       SKIP THIS AND THE BUILD FAILS ("already contains a definition for '_Template'").
//  3. Fill in Name, GitHubUsername and Bio (that is the first part of the lab).
//  4. At home: replace every "throw new NotImplementedException();" with real code.
//
//  Already imported for you: System, System.Collections.Generic.
//  Not allowed: files, network, Console, threads, "while (true)" (CI will reject your PR).
//  Classes whose name starts with "_" are ignored by the wall and by the tests: that is why
//  this template does not appear on the wall.
// ============================================================================
namespace ClassWall.Core.Students;

public class Abdo_Arif_2008 : IStudent
{
    // ---- Profile (lab) ------------------------------------------------------
    public string Name => "Abdo Arif";            // your display name, for example "Ada Lovelace"
    public string GitHubUsername => "Abdo-Arif-2008";  // your GitHub username, for example "ada-l"
    public string Bio => "Backend learner building with C# and .NET.";             // one line about you, at most 140 characters

    // ---- Session 2: strings, if / else --------------------------------------
    public string Greet(string visitorName)
    {
        // Hint: return a friendly sentence that uses visitorName, for example with $"Hello {visitorName}!"
        return $"Hello, {visitorName}!";
    }

    public string GradeFor(int score)
    {
        // Hint: if / else if from the top: below 0 or above 100 is "Invalid", 90 and up is "A", ... (see IStudent.cs)
        if (score < 0 || score > 100)
    return "Invalid";
if (score >= 90)
    return "A";
if (score >= 80)
    return "B";
if (score >= 70)
    return "C";
if (score >= 50)
    return "D";

return "F";
    }
    // ---- Session 3: loops, strings, collections -----------------------------
    public string FizzBuzz(int n)
    {
        // Hint: loop from 1 to n, add each item to a List<string>, then string.Join(", ", list)
        var result = new List<string>();

for (int i = 1; i <= n; i++)
{
    if (i % 15 == 0)
        result.Add("FizzBuzz");
    else if (i % 3 == 0)
        result.Add("Fizz");
    else if (i % 5 == 0)
        result.Add("Buzz");
    else
        result.Add(i.ToString());
}

return string.Join(", ", result);
    }

    public int CountVowels(string text)
    {
        // Hint: foreach (char c in text.ToLower()) and check whether "aeiou" contains c
        if (string.IsNullOrEmpty(text))
    return 0;

int count = 0;
foreach (char c in text.ToLower())
{
    if ("aeiou".Contains(c))
        count++;
}

return count;
    }

    public Dictionary<string, int> WordCount(string text)
    {
        // Hint: remove punctuation, ToLower(), Split(' ', StringSplitOptions.RemoveEmptyEntries), then count in a Dictionary
     var counts = new Dictionary<string, int>();
if (string.IsNullOrWhiteSpace(text))
    return counts;

var cleaned = new System.Text.StringBuilder();
foreach (char c in text.ToLower())
{
    if (char.IsLetterOrDigit(c) || char.IsWhiteSpace(c))
        cleaned.Append(c);
}

var words = cleaned.ToString().Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
foreach (var word in words)
{
    if (counts.ContainsKey(word))
        counts[word]++;
    else
        counts[word] = 1;
}

return counts;
    }
    public List<int> EvenSorted(List<int> numbers)
    {
        // Hint: make a new List<int>, foreach number add it if n % 2 == 0, then call .Sort() on your new list
        var evens = new List<int>();
if (numbers == null)
    return evens;

foreach (int n in numbers)
{
    if (n % 2 == 0)
        evens.Add(n);
}

evens.Sort();
return evens;
    }
}
