using ClassWall.Core;

namespace ClassWall.Web;

/// <summary>How one function behaved when the wall called it once.</summary>
public enum FunctionStatus
{
    /// <summary>It returned a result.</summary>
    Working,

    /// <summary>It still throws NotImplementedException (the template default).</summary>
    NotImplemented,

    /// <summary>It threw any other exception.</summary>
    Crashed,
}

/// <summary>One little dot on a box: a function name and how it behaved.</summary>
public sealed record FunctionDot(string Name, FunctionStatus Status)
{
    public string StatusText => Status switch
    {
        FunctionStatus.Working => "working",
        FunctionStatus.NotImplemented => "not implemented yet",
        _ => "crashed",
    };
}

/// <summary>
/// What a student's box on the wall shows: a greeting, FizzBuzz(15) and one dot per function.
/// It is built ONCE when the home page opens (by calling the student's own code), then reused,
/// so typing in the search box never runs student code again.
/// </summary>
public sealed record WallPreview(WallEntry Entry, string Greeting, string FizzBuzz, IReadOnlyList<FunctionDot> Dots)
{
    /// <summary>Shown instead of a greeting / FizzBuzz line when that call fails.</summary>
    public const string Failed = "—";

    private const int MaxLineLength = 80;

    public int WorkingCount => Dots.Count(d => d.Status == FunctionStatus.Working);

    /// <summary>"6/6 working": the count that goes next to the dots.</summary>
    public string Summary => $"{WorkingCount}/{Dots.Count} working";

    /// <summary>True if the search text is empty or appears in the name or the GitHub username (ignoring capitals).</summary>
    public bool Matches(string search)
    {
        if (string.IsNullOrWhiteSpace(search))
        {
            return true;
        }

        var text = search.Trim();
        return Entry.Name.Contains(text, StringComparison.OrdinalIgnoreCase)
            || Entry.Username.Contains(text, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>Calls the student's code. Any exception is caught, so one student can never break the wall.</summary>
    public static WallPreview Build(WallEntry entry)
    {
        var student = entry.Student;
        var dots = FunctionSpec.All
            .Select(spec => new FunctionDot(spec.Name, StatusOf(spec, student)))
            .ToList();

        return new WallPreview(
            entry,
            OneLine(() => student.Greet("visitor")),
            OneLine(() => student.FizzBuzz(15)),
            dots);
    }

    private static FunctionStatus StatusOf(FunctionSpec spec, IStudent student)
    {
        try
        {
            spec.Invoke(student, spec.DefaultInput);
            return FunctionStatus.Working;
        }
        catch (NotImplementedException)
        {
            return FunctionStatus.NotImplemented;
        }
        catch (Exception)
        {
            return FunctionStatus.Crashed;
        }
    }

    /// <summary>Runs the call and makes the result a single short line. Returns "—" if it failed or gave nothing.</summary>
    private static string OneLine(Func<string> call)
    {
        try
        {
            var text = call();
            if (string.IsNullOrWhiteSpace(text))
            {
                return Failed;
            }

            // Join lines and repeated spaces so the result really is one line.
            text = string.Join(" ", text.Split((char[])null, StringSplitOptions.RemoveEmptyEntries));
            return text.Length <= MaxLineLength ? text : text.Substring(0, MaxLineLength) + "…";
        }
        catch (Exception)
        {
            return Failed;
        }
    }
}
