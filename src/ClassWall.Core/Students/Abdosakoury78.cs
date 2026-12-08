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

public class Abdosakoury78 : IStudent
{
    // ---- Profile (lab) ------------------------------------------------------
    public string Name => "Abdelrahman Housam";            // your display name, for example "Ada Lovelace"
    public string GitHubUsername => "abdosakoury78";  // your GitHub username, for example "ada-l"
    public string Bio => "I learn backend and I watch Anime";             // one line about you, at most 140 characters

    // ---- Session 2: strings, if / else --------------------------------------
    public string Greet(string visitorName)
    {
        return $"Hello {visitorName}, welcome to my page!";
    }

    public string GradeFor(int score)
    {
        if(score < 0 || score > 100)
        {
            return "Invalid";
        }
        else if(score >= 90)
        {
            return "A";
        }
        else if(score >= 80)
        {
            return "B";
        }
        else if(score >= 70)
        {
            return "C";
        }
        else if(score >= 50)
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
        if(n < 1)
        {
            return "";
        }
        List<string> result = new List<string>();
        for (int i = 1; i <= n; i++)
        {
            if(i % 3 == 0 && i % 5 == 0)
            {
                result.Add("FizzBuzz");
            }else if(i % 3 == 0)
            {
                result.Add("Fizz");
            }else if(i % 5 == 0)
            {
                result.Add("Buzz");
            }else
            {
                result.Add(i.ToString());
            }
        }
        return string.Join(", ", result);
    }

    public int CountVowels(string text)
    {
        // Hint: foreach (char c in text.ToLower()) and check whether "aeiou" contains c
        int count = 0;
        foreach (char c in text.ToLower())
        {
            if("aeiou".Contains(c))
            {
                count++;
            }
        }
        return count;
    }

    public Dictionary<string, int> WordCount(string text)
    {
        // Hint: remove punctuation, ToLower(), Split(' ', StringSplitOptions.RemoveEmptyEntries), then count in a Dictionary
        if(text == null || text.Length == 0)
        {
            return new Dictionary<string, int>();
        }
        Dictionary<string, int> wordCount = new Dictionary<string, int>();
        foreach (char c in text)
        {
            if (char.IsPunctuation(c))
            {
                text = text.Replace(c.ToString(), "");
            }
        }

        string[] words = text.ToLower().Split(new char[] { ' ', '\t', '\n' }, StringSplitOptions.RemoveEmptyEntries);
        foreach (string w in words)
        {
            if(wordCount.ContainsKey(w))
            {
                wordCount[w]++;
            }
            else
            {
                wordCount[w] = 1;
            }
        }
        return wordCount;
    }

    public List<int> EvenSorted(List<int> numbers)
    {
        if(numbers.Count == 0 || numbers == null)
        {
            return new List<int>();
        }

        List<int> ints = new List<int>();
        foreach(int n in numbers)
        {
            if(n % 2 == 0)
            {
                ints.Add(n);
            }
        }
        ints.Sort();
        return ints;
    }
}
