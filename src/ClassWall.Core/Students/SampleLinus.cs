// Instructor example (shorter, LINQ style). A sample, not a real student.
namespace ClassWall.Core.Students;

public class SampleLinus : IStudent
{
    public string Name => "Sample Linus";
    public string GitHubUsername => "SampleLinus";
    public string Bio => "Instructor example written in a shorter LINQ style. Same results, fewer lines.";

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

    public string FizzBuzz(int n) =>
        string.Join(", ", Enumerable.Range(1, Math.Max(n, 0)).Select(i =>
            i % 15 == 0 ? "FizzBuzz" : i % 3 == 0 ? "Fizz" : i % 5 == 0 ? "Buzz" : i.ToString()));

    public int CountVowels(string text) => text.Count(c => "aeiou".Contains(char.ToLower(c)));

    public Dictionary<string, int> WordCount(string text)
    {
        var cleaned = new string(text.ToLower().Where(c => !char.IsPunctuation(c)).ToArray());
        return cleaned
            .Split((char[])null, StringSplitOptions.RemoveEmptyEntries)
            .GroupBy(word => word)
            .ToDictionary(group => group.Key, group => group.Count());
    }

    public List<int> EvenSorted(List<int> numbers) =>
        numbers.Where(n => n % 2 == 0).OrderBy(n => n).ToList();
}
