using System.Globalization;
using ClassWall.Core;

namespace ClassWall.Web;

public enum InputKind
{
    Text,
    Number,
    NumberList,
}

/// <summary>Describes one function card on a student page: its input box and how to call it.</summary>
public sealed record FunctionSpec(string Name, string Signature, InputKind Kind, string DefaultInput, Func<IStudent, string, string> Invoke)
{
    public static IReadOnlyList<FunctionSpec> All { get; } = new[]
    {
        new FunctionSpec("Greet", "string Greet(string visitorName)", InputKind.Text, "Sam",
            (s, input) => Quote(s.Greet(input))),
        new FunctionSpec("GradeFor", "string GradeFor(int score)", InputKind.Number, "85",
            (s, input) => Quote(s.GradeFor(ParseInt(input)))),
        new FunctionSpec("FizzBuzz", "string FizzBuzz(int n)", InputKind.Number, "15",
            (s, input) => Quote(s.FizzBuzz(ParseInt(input)))),
        new FunctionSpec("CountVowels", "int CountVowels(string text)", InputKind.Text, "Hello World",
            (s, input) => s.CountVowels(input).ToString(CultureInfo.InvariantCulture)),
        new FunctionSpec("WordCount", "Dictionary<string, int> WordCount(string text)", InputKind.Text, "The cat and the hat.",
            (s, input) => Format(s.WordCount(input))),
        new FunctionSpec("EvenSorted", "List<int> EvenSorted(List<int> numbers)", InputKind.NumberList, "5, 2, 8, 1, 4",
            (s, input) => Format(s.EvenSorted(ParseList(input)))),
    };

    /// <summary>Calls the function and turns every possible problem into a friendly message.</summary>
    public (bool Ok, string Text) Run(IStudent student, string input)
    {
        try
        {
            var result = Invoke(student, input ?? "");
            return (true, result);
        }
        catch (NotImplementedException)
        {
            return (false, "Not implemented yet.");
        }
        catch (FormatException)
        {
            return (false, "Please type a valid input (numbers only here).");
        }
        catch (Exception ex)
        {
            return (false, $"This code crashed: {ex.GetType().Name}: {ex.Message}");
        }
    }

    private static string Quote(string text) => text == null ? "null" : "\"" + text + "\"";

    private static int ParseInt(string input) => int.Parse(input.Trim(), CultureInfo.InvariantCulture);

    private static List<int> ParseList(string input) =>
        input.Split(new[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries).Select(ParseInt).ToList();

    private static string Format(List<int> numbers) =>
        numbers == null ? "null" : "[" + string.Join(", ", numbers) + "]";

    private static string Format(Dictionary<string, int> counts) =>
        counts == null ? "null" : "{ " + string.Join(", ", counts.Select(p => $"\"{p.Key}\": {p.Value}")) + " }";
}
