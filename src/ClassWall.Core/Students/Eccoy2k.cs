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
using System.Text.RegularExpressions;
namespace ClassWall.Core.Students;

public class Eccoy2k : IStudent
{
    // ---- Profile (lab) ------------------------------------------------------
    public string Name => "Omar Mohamed Farid";            // your display name, for example "Ada Lovelace"
    public string GitHubUsername => "eccoy2k";  // your GitHub username, for example "ada-l"
    public string Bio => "Well hi there! :^D";             // one line about you, at most 140 characters

    // ---- Session 2: strings, if / else --------------------------------------
    public string Greet(string visitorName)
    {
        // Hint: return a friendly sentence that uses visitorName, for example with $"Hello {visitorName}!"
        if (visitorName is "")
            return "Hm mysterious. Welcome anyaway, stranger!";

        else
            return $"Oh, a newcomer? Hi there, {visitorName}";
    }

    public string GradeFor(int score)
    {
        // Hint: if / else if from the top: below 0 or above 100 is "Invalid", 90 and up is "A", ... (see IStudent.cs)
        if (score > 100 || score < 0)
        {
            return "Invalid";

        }
        else
        {
            if (score >= 90)
                return "A";
            else if (score >= 80)
                return "B";
            else if (score >= 70)
                return "C";
            else if (score >= 50)
                return "D";
            else
                return "F";
        }


    }
    // ---- Session 3: loops, strings, collections -----------------------------
    public string FizzBuzz(int n)
    {
        // Hint: loop from 1 to n, add each item to a List<string>, then string.Join(", ", list)
        List<string> input = new List<string>();
        for (int i = 1; i <= n; i++)
        {
            string buffer = "";
            if (i % 3 == 0)
                buffer = "Fizz";

            if (i % 5 == 0)
                buffer += "Buzz";

            if (buffer == "")
                buffer = i.ToString();

            input.Add(buffer);
        }
        return string.Join(", ", input);
    }

    public int CountVowels(string text)
    {
        // Hint: foreach (char c in text.ToLower()) and check whether "aeiou" contains c
        int count = 0;
        text = text.ToLower();
        foreach (char letter in text)
        {
            if ("aeiou".Contains(letter))
                count++;
        }
        return count;
    }

    public Dictionary<string, int> WordCount(string text)
    {
        // Hint: remove punctuation, ToLower(), Split(' ', StringSplitOptions.RemoveEmptyEntries), then count in a Dictionary
        text = text.ToLower();
        text = Regex.Replace(text, @"[^\w\s]", "");
        string[] words = text.Split(
            (char[])null,
            StringSplitOptions.RemoveEmptyEntries
        );

        Dictionary<string, int> wordCount = new Dictionary<string, int>();

        foreach (string word in words)
        {
            wordCount[word] = wordCount.GetValueOrDefault(word) + 1;
        }

        return wordCount;

    }

    public List<int> EvenSorted(List<int> numbers)
    {
        // Hint: make a new List<int>, foreach number add it if n % 2 == 0, then call .Sort() on your new list
        List<int> even = new List<int>();
        foreach (int number in numbers)
        {
            if (number % 2 == 0)
                even.Add(number);
        }
        even.Sort();
        return even;
    }
}
