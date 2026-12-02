namespace ClassWall.Core.Students;

public class AnAccount01 : IStudent
{
    public string Name => "Fork Tester";
    public string GitHubUsername => "AnAccount01";
    public string Bio => "End-to-end test of the fork pull request flow.";

    public string Greet(string visitorName)
    {
        if (string.IsNullOrWhiteSpace(visitorName))
        {
            return "Hello, stranger!";
        }

        return $"Hello {visitorName}!";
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

    public string FizzBuzz(int n)
    {
        var items = new List<string>();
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
        var counts = new Dictionary<string, int>();
        var cleaned = new System.Text.StringBuilder();
        foreach (char c in text.ToLower())
        {
            if (!char.IsPunctuation(c))
            {
                cleaned.Append(c);
            }
        }

        string[] words = cleaned.ToString().Split(new[] { ' ', '\t', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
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
        var result = new List<int>();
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
