
namespace ClassWall.Core.Students;

public class Omar_Ahmed2005 : IStudent
{
    // Profile
    public string Name => "Omar Ahmed";

    public string GitHubUsername => "Omar-Ahmed2005";

    public string Bio => "Computer Science student interested in backend development and building useful software.";

    // Session 2: Strings, if / else

    public string Greet(string visitorName)
    {
        return $"Hello {visitorName}, welcome to my page!";
    }

    public string GradeFor(int score)
    {
        if (score < 0 || score > 100)
            return "Invalid";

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

    // Session 3: Loops, strings, collections

    public string FizzBuzz(int n)
    {
        List<string> result = new List<string>();

        for (int i = 1; i <= n; i++)
        {
            if (i % 3 == 0 && i % 5 == 0)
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
        if (string.IsNullOrEmpty(text))
            return 0;

        int count = 0;
        string vowels = "aeiou";

        foreach (char c in text.ToLower())
        {
            if (vowels.Contains(c))
                count++;
        }

        return count;
    }

    public Dictionary<string, int> WordCount(string text)
    {
        Dictionary<string, int> words = new Dictionary<string, int>();

        if (string.IsNullOrWhiteSpace(text))
            return words;

        char[] cleanedChars = new char[text.Length];
        int index = 0;

        foreach (char c in text)
        {
            if (!char.IsPunctuation(c))
            {
                cleanedChars[index] = char.ToLower(c);
                index++;
            }
        }

        string cleanedText = new string(cleanedChars, 0, index);

        string[] splitWords = cleanedText.Split(
            (char[])null,
            StringSplitOptions.RemoveEmptyEntries
        );

        foreach (string word in splitWords)
        {
            if (words.ContainsKey(word))
                words[word]++;
            else
                words[word] = 1;
        }

        return words;
    }

    public List<int> EvenSorted(List<int> numbers)
    {
        List<int> result = new List<int>();

        if (numbers == null)
            return result;

        foreach (int n in numbers)
        {
            if (n % 2 == 0)
                result.Add(n);
        }

        result.Sort();

        return result;
    }
}
