using System.IO;
using System.Text.RegularExpressions;

namespace ClassWall.Core;

/// <summary>
/// Finds every student automatically, so nobody has to edit a shared list (no merge conflicts!).
/// A student is any public, non-abstract class that implements <see cref="IStudent"/>,
/// lives in this assembly and has a public parameterless constructor.
/// Classes whose name starts with an underscore (the template, "_Template") are NOT students.
/// </summary>
public static class StudentRegistry
{
    /// <summary>All student classes, sorted by class name.</summary>
    public static IReadOnlyList<Type> StudentTypes { get; } =
        typeof(IStudent).Assembly.GetTypes()
            .Where(t => typeof(IStudent).IsAssignableFrom(t))
            .Where(t => t.IsClass && !t.IsAbstract && t.IsPublic)
            .Where(t => !t.Name.StartsWith('_'))
            .Where(t => t.GetConstructor(Type.EmptyTypes) != null)
            .OrderBy(t => t.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();

    /// <summary>Creates a fresh instance of a student class.</summary>
    public static IStudent Create(Type studentType) => (IStudent)Activator.CreateInstance(studentType)!;

    /// <summary>Creates one instance of every student.</summary>
    public static IReadOnlyList<IStudent> CreateAll() => StudentTypes.Select(Create).ToList();

    /// <summary>The class (and file) name a GitHub username must use: hyphens become underscores,
    /// a leading digit gets a "U" in front. Compare it ignoring upper/lower case.</summary>
    public static string ExpectedClassName(string gitHubUsername)
    {
        var name = (gitHubUsername ?? "").Trim().Replace('-', '_');
        return name.Length > 0 && char.IsDigit(name[0]) ? "U" + name : name;
    }

    /// <summary>The source code of a student class (read from the embedded Students/&lt;Class&gt;.cs), or null.</summary>
    public static string GetSourceCode(Type studentType)
    {
        var assembly = studentType.Assembly;
        var resourceName = assembly.GetManifestResourceNames()
            .FirstOrDefault(n => n.Equals($"Students/{studentType.Name}.cs", StringComparison.OrdinalIgnoreCase));
        if (resourceName == null)
        {
            return null;
        }

        using var stream = assembly.GetManifestResourceStream(resourceName)!;
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }

    /// <summary>True if the text looks like a valid GitHub username (letters, digits, single hyphens, max 39).</summary>
    public static bool IsValidGitHubUsername(string username) =>
        username != null && Regex.IsMatch(username, "^[A-Za-z0-9]([A-Za-z0-9]|-(?=[A-Za-z0-9])){0,38}$");
}
