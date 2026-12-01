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
    public static IReadOnlyList<Type> StudentTypes { get; } = FindStudentTypes();

    private static List<Type> FindStudentTypes()
    {
        var found = new List<Type>();
        foreach (var type in typeof(IStudent).Assembly.GetTypes())
        {
            var isStudent = typeof(IStudent).IsAssignableFrom(type)
                && type.IsClass && !type.IsAbstract && type.IsPublic
                && !type.Name.StartsWith('_')
                && type.GetConstructor(Type.EmptyTypes) != null;
            if (isStudent)
            {
                found.Add(type);
            }
        }

        found.Sort((a, b) => StringComparer.OrdinalIgnoreCase.Compare(a.Name, b.Name));
        return found;
    }

    /// <summary>Creates a fresh instance of a student class.</summary>
    public static IStudent Create(Type studentType) => (IStudent)Activator.CreateInstance(studentType)!;

    /// <summary>Creates one instance of every student.</summary>
    public static IReadOnlyList<IStudent> CreateAll()
    {
        var students = new List<IStudent>();
        foreach (var type in StudentTypes)
        {
            students.Add(Create(type));
        }

        return students;
    }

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
        string resourceName = null;
        foreach (var name in assembly.GetManifestResourceNames())
        {
            if (name.Equals($"Students/{studentType.Name}.cs", StringComparison.OrdinalIgnoreCase))
            {
                resourceName = name;
                break;
            }
        }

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
