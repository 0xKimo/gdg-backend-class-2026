// Instructor example (shorter style: switch expressions and built-in List methods). A sample, not a real student.
namespace ClassWall.Core.Students;

public class SampleLinus : IStudent
{
    public string Name => "Sample Linus";
    public string GitHubUsername => "SampleLinus";
    public string Bio => "Instructor example in a shorter style: switch expressions and built-in List methods.";

    public string Greet(string visitorName) =>
        string.IsNullOrWhiteSpace(visitorName) ? "Hey you! Thanks for stopping by." : $"Hey {visitorName}! Thanks for stopping by.";

    public string GradeFor(int score) => score switch
    {
        < 0 or > 100 => "Invalid",
        >= 90 => "A",
        >= 80 => "B",
        >= 70 => "C",
        >= 50 => "D",
        _ => "F",
    };

    public string FizzBuzz(int n)
    {
        var items = new List<string>();
        for (var i = 1; i <= n; i++)
        {
            items.Add(i % 15 == 0 ? "FizzBuzz" : i % 3 == 0 ? "Fizz" : i % 5 == 0 ? "Buzz" : i.ToString());
        }

        return string.Join(", ", items);
    }

    public int CountVowels(string text)
    {
        var count = 0;
        foreach (var c in text.ToLower())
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
        var cleaned = "";
        foreach (var c in text.ToLower())
        {
            if (!char.IsPunctuation(c))
            {
                cleaned += c;
            }
        }

        var counts = new Dictionary<string, int>();
        foreach (var word in cleaned.Split((char[])null, StringSplitOptions.RemoveEmptyEntries))
        {
            counts.TryGetValue(word, out var soFar);
            counts[word] = soFar + 1;
        }

        return counts;
    }

    public List<int> EvenSorted(List<int> numbers)
    {
        var evens = new List<int>();
        foreach (var n in numbers)
        {
            if (n % 2 == 0)
            {
                evens.Add(n);
            }
        }

        evens.Sort();
        return evens;
    }
}
