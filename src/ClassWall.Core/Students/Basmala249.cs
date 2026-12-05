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

public class Basmala249 : IStudent
{
    // ---- Profile (lab) ------------------------------------------------------
    public string Name => "Basmala Ahmed Ali Ibrahim";            // your display name, for example "Ada Lovelace"
    public string GitHubUsername => "basmala249";  // your GitHub username, for example "ada-l"
    public string Bio => "I am a passionate programmer.";             // one line about you, at most 140 characters

    // ---- Session 2: strings, if / else --------------------------------------
    public string Greet(string visitorName)
    {
       if (string.IsNullOrWhiteSpace(visitorName))
        {
            return "Hello, stranger! Welcome to my page.";
        }
        else
        {
            return $"Hello, {visitorName}!";
        }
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
        // Hint: loop from 1 to n, add each item to a List<string>, then string.Join(", ", list)
        List<string> items = new List<string>();
        for(int i = 1 ; i <= n ; i++)
        {
            if(i % 3 == 0 && i % 5 == 0)
            {
                items.Add("FizzBuzz");
            }
            else if(i % 3 == 0)
            {
                items.Add("Fizz");
            }
            else if(i % 5 == 0)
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
       List<char> vowels = new List<char>() {'a', 'e', 'i', 'o', 'u'};
        int count = 0;
        foreach(char c in text.ToLower())
        {
            if(vowels.Contains(c))
            {
                count++;
            }
        }
        return count;
    }

    public Dictionary<string, int> WordCount(string text)
    {
        // Hint: remove punctuation, ToLower(), Split(' ', StringSplitOptions.RemoveEmptyEntries), then count in a Dictionary
        foreach (char c in text)
        {
            if (char.IsPunctuation(c))
            {
                text = text.Replace(c.ToString(), "");
            }
        }
        string[] words = words = text.ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        Dictionary<string, int> wordCount = new Dictionary<string, int>();
        foreach(string word in words)
        {
            if(!string.IsNullOrWhiteSpace(word))
            {
                wordCount[word] = wordCount.ContainsKey(word) ? wordCount[word] + 1 : 1;
            }
        }
        return wordCount;
    }

    public List<int> EvenSorted(List<int> numbers)
    {
        // Hint: make a new List<int>, foreach number add it if n % 2 == 0, then call .Sort() on your new list
        List <int> addtion = new List<int>();
        foreach(int n in numbers)
        {
            if(n % 2 == 0)
            {
                addtion.Add(n);
            }
        }
        addtion.Sort();
        return addtion;
    }
    
}
