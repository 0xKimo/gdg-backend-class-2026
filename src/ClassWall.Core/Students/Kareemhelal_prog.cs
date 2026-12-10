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

public class Kareemhelal_prog : IStudent
{
    // ---- Profile (lab) ------------------------------------------------------
    public string Name => "Kareem Helal";            // your display name, for example "Ada Lovelace"
    public string GitHubUsername => "kareemhelal-prog";  // your GitHub username, for example "ada-l"
    public string Bio => "IT student passionate about software development.";             // one line about you, at most 140 characters

    // ---- Session 2: strings, if / else --------------------------------------
    public string Greet(string visitorName)
    {
       return $"Hello {visitorName}, welcome to my page!";
    }

    public string GradeFor(int score)
    {
    if (score < 0 || score > 100)
    {
        return "Invalid";
    }
    else if (score >= 90)
    {
        return "A";
    }
    else if (score >= 80)
    {
        return "B";
    }
    else if (score >= 70)
    {
        return "C";
    }
    else if (score >= 50)
    {
        return "D";
    }
    else
    {
        return "F";
    }
    }

    // ---- Session 3: loops, strings, collections -----------------------------
    public string FizzBuzz(int n)
    {
    if (n <= 0)
    {
        return "";
    }

    List<string> items = new List<string>();
    for (int i = 1; i <= n; i++)
    {
        if (i % 15 == 0)
        {
            items.Add("FizzBuzz");
        }
        else if (i % 3 == 0)
        {
            items.Add("Fizz");
        }
        else if (i % 5 == 0)
        {
            items.Add("Buzz");
        }
        else
        {
            items.Add(i.ToString());
        }
    }
    return string.Join(", ", items);
    }

    public int CountVowels(string text)
    {
    if (string.IsNullOrEmpty(text))
    {
        return 0;
    }

    int count = 0;
    foreach (char c in text.ToLower())
    {
        if ("aeiou".Contains(c))
        {
            count++;
        }
    }
    return count;
    }

    public Dictionary<string, int> WordCount(string text)
    {
    Dictionary<string, int> counts = new Dictionary<string, int>();
    if (string.IsNullOrWhiteSpace(text))
    {
        return counts;
    }

    string cleaned = "";
    foreach (char c in text.ToLower())
    {
        if (!char.IsPunctuation(c))
        {
            cleaned += c;
        }
    }

    string[] words = cleaned.Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
    foreach (string word in words)
    {
        if (counts.ContainsKey(word))
        {
            counts[word]++;
        }
        else
        {
            counts[word] = 1;
        }
    }
    return counts;
    }
    
    public List<int> EvenSorted(List<int> numbers)
    {
    List<int> result = new List<int>();
    if (numbers == null)
    {
        return result;
    }

    foreach (int n in numbers)
    {
        if (n % 2 == 0)
        {
            result.Add(n);
        }
    }
    result.Sort();
    return result;
    }
}
