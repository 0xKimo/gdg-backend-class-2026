using ClassWall.Core;
using ClassWall.Web;
using Xunit;

namespace ClassWall.Tests;

/// <summary>Tests for the mini-preview on each box of the wall. The fake students live here, NOT in Students/.</summary>
public class WallPreviewTests
{
    [Fact]
    public void Sample_student_gets_six_green_dots()
    {
        var preview = WallPreview.Build(EntryFor(new WorkingFake()));

        Assert.Equal(6, preview.Dots.Count);
        Assert.All(preview.Dots, d => Assert.Equal(FunctionStatus.Working, d.Status));
        Assert.Equal("6/6 working", preview.Summary);
    }

    [Fact]
    public void Preview_shows_the_greeting_and_fizzbuzz_of_the_student()
    {
        var preview = WallPreview.Build(EntryFor(new WorkingFake()));

        Assert.Equal("Hello visitor! Welcome to my page.", preview.Greeting);
        Assert.StartsWith("1, 2, Fizz, 4, Buzz", preview.FizzBuzz);
        Assert.EndsWith("FizzBuzz", preview.FizzBuzz);
    }

    [Fact]
    public void Dots_follow_the_function_order_of_the_function_cards()
    {
        var preview = WallPreview.Build(EntryFor(new WorkingFake()));

        Assert.Equal(
            new[] { "Greet", "GradeFor", "FizzBuzz", "CountVowels", "WordCount", "EvenSorted" },
            preview.Dots.Select(d => d.Name));
    }

    [Fact]
    public void NotImplemented_functions_are_grey_and_the_line_shows_a_dash()
    {
        var preview = WallPreview.Build(EntryFor(new ThrowingStudent(() => new NotImplementedException())));

        Assert.All(preview.Dots, d => Assert.Equal(FunctionStatus.NotImplemented, d.Status));
        Assert.Equal("0/6 working", preview.Summary);
        Assert.Equal(WallPreview.Failed, preview.Greeting);
        Assert.Equal(WallPreview.Failed, preview.FizzBuzz);
    }

    [Fact]
    public void Other_exceptions_are_red_and_do_not_crash_the_page()
    {
        var preview = WallPreview.Build(EntryFor(new ThrowingStudent(() => new InvalidOperationException("boom"))));

        Assert.All(preview.Dots, d => Assert.Equal(FunctionStatus.Crashed, d.Status));
        Assert.Equal(WallPreview.Failed, preview.Greeting);
        Assert.Equal(WallPreview.Failed, preview.FizzBuzz);
    }

    [Fact]
    public void Each_function_gets_its_own_status()
    {
        // Only GradeFor throws; the others work.
        var preview = WallPreview.Build(EntryFor(new WorkingFake { GradeError = new NotImplementedException() }));

        Assert.Equal(5, preview.WorkingCount);
        Assert.Equal(FunctionStatus.NotImplemented, preview.Dots.Single(d => d.Name == "GradeFor").Status);
    }

    [Fact]
    public void Null_results_and_long_lines_are_handled()
    {
        var preview = WallPreview.Build(EntryFor(new WorkingFake { GreetResult = null, FizzBuzzResult = new string('x', 500) + "\nsecond line" }));

        Assert.Equal(WallPreview.Failed, preview.Greeting);
        Assert.DoesNotContain('\n', preview.FizzBuzz);
        Assert.True(preview.FizzBuzz.Length <= 81);
    }

    [Theory]
    [InlineData("", true)]
    [InlineData("   ", true)]
    [InlineData("ada", true)]
    [InlineData("LOVE", true)]
    [InlineData("Ada-L", true)]
    [InlineData("zzz", false)]
    public void Search_matches_name_or_username_ignoring_capitals(string search, bool expected)
    {
        var preview = WallPreview.Build(EntryFor(new WorkingFake()));

        Assert.Equal(expected, preview.Matches(search));
    }

    [Fact]
    public void Search_does_not_look_at_the_bio()
    {
        var preview = WallPreview.Build(EntryFor(new WorkingFake()));

        Assert.False(preview.Matches("secret-bio-word"));
    }

    [Fact]
    public void Fake_students_are_not_found_by_the_registry()
    {
        // Discovery only scans the ClassWall.Core assembly, so the fakes below never appear on the real wall.
        var names = StudentRegistry.StudentTypes.Select(t => t.Name).ToList();

        Assert.DoesNotContain(nameof(WorkingFake), names);
        Assert.DoesNotContain(nameof(ThrowingStudent), names);
    }

    [Fact]
    public void Real_students_all_build_a_preview_without_crashing()
    {
        foreach (var entry in WallEntry.LoadAll())
        {
            var preview = WallPreview.Build(entry);

            Assert.Equal(6, preview.Dots.Count);
        }
    }

    private static WallEntry EntryFor(IStudent student) => new()
    {
        Type = student.GetType(),
        Student = student,
        Name = student.Name,
        Username = student.GitHubUsername,
        Bio = student.Bio,
    };

    /// <summary>A working fake. Each result can be changed so a test can break one function.</summary>
    private sealed class WorkingFake : IStudent
    {
        public Exception GradeError { get; init; }
        public string GreetResult { get; init; } = "Hello visitor! Welcome to my page.";
        public string FizzBuzzResult { get; init; } = "1, 2, Fizz, 4, Buzz, Fizz, 7, 8, Fizz, Buzz, 11, Fizz, 13, 14, FizzBuzz";

        public string Name => "Ada Lovelace";
        public string GitHubUsername => "ada-l";
        public string Bio => "secret-bio-word";

        public string Greet(string visitorName) => GreetResult;

        public string GradeFor(int score) => GradeError != null ? throw GradeError : "B";

        public string FizzBuzz(int n) => FizzBuzzResult;

        public int CountVowels(string text) => 3;

        public Dictionary<string, int> WordCount(string text) => new() { ["the"] = 2 };

        public List<int> EvenSorted(List<int> numbers) => new() { 2, 4, 8 };
    }

    /// <summary>A fake whose every function throws the given exception.</summary>
    private sealed class ThrowingStudent : IStudent
    {
        private readonly Func<Exception> makeError;

        public ThrowingStudent(Func<Exception> makeError) => this.makeError = makeError;

        public string Name => "Throwing Student";
        public string GitHubUsername => "throwing";
        public string Bio => "Always throws.";

        public string Greet(string visitorName) => throw makeError();

        public string GradeFor(int score) => throw makeError();

        public string FizzBuzz(int n) => throw makeError();

        public int CountVowels(string text) => throw makeError();

        public Dictionary<string, int> WordCount(string text) => throw makeError();

        public List<int> EvenSorted(List<int> numbers) => throw makeError();
    }
}
