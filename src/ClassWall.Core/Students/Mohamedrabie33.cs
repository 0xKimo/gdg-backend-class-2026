
using System;
using System.Collections.Generic;
using System.Text;

namespace ClassWall.Core;

public class Mohamedrabie33 : IStudent
{
    public string Name => "Mohamed Rabie";

    public string GitHubUsername => "mohamedrabie33";

    public string Bio => "Computer Science Student";

    public string Greet(string visitorName)
    {
        return "Hello " + visitorName + ", welcome to my page!";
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

    public string FizzBuzz(int n)
    {
        StringBuilder result = new StringBuilder();

        for (int i = 1; i <= n; i++)
        {
            if (i > 1)
                result.Append(", ");

            if (i % 15 == 0)
                result.Append("FizzBuzz");
            else if (i % 3 == 0)
                result.Append("Fizz");
            else if (i % 5 == 0)
                result.Append("Buzz");
            else
                result.Append(i);
        }

        return result.ToString();
    }

    public int CountVowels(string text)
    {
        if (text == null)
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
        Dictionary<string, int> words =
            new Dictionary<string, int>();

        if (string.IsNullOrWhiteSpace(text))
            return words;

        StringBuilder word = new StringBuilder();

        foreach (char c in text.ToLower())
        {
            if (char.IsWhiteSpace(c))
            {
                AddWord(words, word);
            }
            else if (!char.IsPunctuation(c))
            {
                word.Append(c);
            }
        }

        AddWord(words, word);

        return words;
    }

    private void AddWord(
        Dictionary<string, int> words,
        StringBuilder word)
    {
        string value = word.ToString();

        if (value.Length > 0)
        {
            if (words.ContainsKey(value))
                words[value]++;
            else
                words[value] = 1;
        }

        word.Clear();
    }

    public List<int> EvenSorted(List<int> numbers)
    {
        List<int> result = new List<int>();

        if (numbers == null)
            return result;

        foreach (int number in numbers)
        {
            if (number % 2 == 0)
                result.Add(number);
        }

        result.Sort();

        return result;
    }
}
