using Xunit;

namespace ClassWall.Tests;

/// <summary>The homework part: every function, checked with the rules written in IStudent.cs.</summary>
public class FunctionTests : StudentTestBase
{
    private static readonly (int Score, string Grade)[] GradeTable =
    {
        (100, "A"), (95, "A"), (90, "A"),
        (89, "B"), (80, "B"),
        (79, "C"), (70, "C"),
        (69, "D"), (50, "D"),
        (49, "F"), (0, "F"),
        (-1, "Invalid"), (101, "Invalid"), (1000, "Invalid"),
    };

    // ---- Session 2 -----------------------------------------------------------

    [Theory]
    [MemberData(nameof(Students))]
    public void Greet_returns_something(string className)
    {
        var student = Create(className);

        Assert.False(string.IsNullOrWhiteSpace(Run(() => student.Greet("Sam"))), "Greet(\"Sam\") returned an empty text.");
        Assert.False(string.IsNullOrWhiteSpace(Run(() => student.Greet(""))), "Greet(\"\") returned an empty text.");
    }

    [Theory]
    [MemberData(nameof(Students))]
    public void GradeFor_gives_the_right_letter(string className)
    {
        var student = Create(className);

        foreach (var (score, expected) in GradeTable)
        {
            Assert.True(
                expected == Run(() => student.GradeFor(score)),
                $"GradeFor({score}) should be \"{expected}\".");
        }
    }

    // ---- Session 3 -----------------------------------------------------------

    [Theory]
    [MemberData(nameof(Students))]
    public void FizzBuzz_counts_up_to_n(string className)
    {
        var student = Create(className);

        Assert.Equal("1", Run(() => student.FizzBuzz(1)));
        Assert.Equal("1, 2, Fizz", Run(() => student.FizzBuzz(3)));
        Assert.Equal("1, 2, Fizz, 4, Buzz", Run(() => student.FizzBuzz(5)));
        Assert.Equal(
            "1, 2, Fizz, 4, Buzz, Fizz, 7, 8, Fizz, Buzz, 11, Fizz, 13, 14, FizzBuzz",
            Run(() => student.FizzBuzz(15)));
    }

    [Theory]
    [MemberData(nameof(Students))]
    public void FizzBuzz_gives_empty_text_for_zero_or_negative(string className)
    {
        var student = Create(className);

        Assert.Equal("", Run(() => student.FizzBuzz(0)));
        Assert.Equal("", Run(() => student.FizzBuzz(-3)));
    }

    [Theory]
    [MemberData(nameof(Students))]
    public void CountVowels_counts_a_e_i_o_u_in_any_case(string className)
    {
        var student = Create(className);

        Assert.Equal(3, Run(() => student.CountVowels("Hello World")));
        Assert.Equal(5, Run(() => student.CountVowels("AEIOU")));
        Assert.Equal(5, Run(() => student.CountVowels("aeiou")));
        Assert.Equal(1, Run(() => student.CountVowels("Why? Yes!")));
        Assert.Equal(0, Run(() => student.CountVowels("rhythm")));
        Assert.Equal(0, Run(() => student.CountVowels("")));
    }

    [Theory]
    [MemberData(nameof(Students))]
    public void WordCount_counts_lowercase_words(string className)
    {
        var student = Create(className);

        Assert.Equal(
            new Dictionary<string, int> { ["the"] = 2, ["cat"] = 1, ["and"] = 1, ["hat"] = 1 },
            Run(() => student.WordCount("The cat and the hat.")));
        Assert.Equal(
            new Dictionary<string, int> { ["hello"] = 2, ["world"] = 1 },
            Run(() => student.WordCount("Hello, hello! World.")));
    }

    [Theory]
    [MemberData(nameof(Students))]
    public void WordCount_handles_extra_spaces_punctuation_and_empty_text(string className)
    {
        var student = Create(className);

        Assert.Equal(
            new Dictionary<string, int> { ["a"] = 2, ["b"] = 1 },
            Run(() => student.WordCount("  a   b \t a ")));
        Assert.Equal(
            new Dictionary<string, int> { ["hi"] = 1, ["there"] = 1 },
            Run(() => student.WordCount("Hi , there")));
        Assert.Empty(Run(() => student.WordCount("")));
    }

    // ---- Session 4 -----------------------------------------------------------

    [Theory]
    [MemberData(nameof(Students))]
    public void EvenSorted_keeps_only_even_numbers_ascending(string className)
    {
        var student = Create(className);

        Assert.Equal(new List<int> { 2, 4, 8 }, Run(() => student.EvenSorted(new List<int> { 5, 2, 8, 1, 4 })));
        Assert.Equal(new List<int> { 2, 2, 4, 8 }, Run(() => student.EvenSorted(new List<int> { 5, 2, 8, 1, 4, 2 })));
        Assert.Equal(new List<int> { -4, -2, 0 }, Run(() => student.EvenSorted(new List<int> { 0, -2, 3, -4 })));
    }

    [Theory]
    [MemberData(nameof(Students))]
    public void EvenSorted_returns_an_empty_list_when_there_is_nothing(string className)
    {
        var student = Create(className);

        var none = Run(() => student.EvenSorted(new List<int> { 1, 3, 5 }));
        var empty = Run(() => student.EvenSorted(new List<int>()));

        Assert.NotNull(none);
        Assert.Empty(none);
        Assert.NotNull(empty);
        Assert.Empty(empty);
    }

    [Theory]
    [MemberData(nameof(Students))]
    public void EvenSorted_does_not_change_the_input_list(string className)
    {
        var student = Create(className);
        var input = new List<int> { 4, 3, 2 };

        Run(() => student.EvenSorted(input));

        Assert.Equal(new List<int> { 4, 3, 2 }, input);
    }
}
