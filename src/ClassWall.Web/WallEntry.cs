using ClassWall.Core;

namespace ClassWall.Web;

/// <summary>One student as the website needs them. Reading a profile property can never crash the page.</summary>
public sealed class WallEntry
{
    public required Type Type { get; init; }
    public required IStudent Student { get; init; }
    public required string Name { get; init; }
    public required string Username { get; init; }
    public required string Bio { get; init; }

    public static IReadOnlyList<WallEntry> LoadAll() =>
        StudentRegistry.StudentTypes.Select(Load).ToList();

    public static WallEntry Find(string username) =>
        LoadAll().FirstOrDefault(e => string.Equals(e.Username, username, StringComparison.OrdinalIgnoreCase));

    private static WallEntry Load(Type type)
    {
        var student = StudentRegistry.Create(type);
        return new WallEntry
        {
            Type = type,
            Student = student,
            Name = Safe(() => student.Name, type.Name),
            Username = Safe(() => student.GitHubUsername, type.Name),
            Bio = Safe(() => student.Bio, ""),
        };
    }

    private static string Safe(Func<string> read, string fallback)
    {
        try
        {
            var value = read();
            return string.IsNullOrWhiteSpace(value) ? fallback : value;
        }
        catch (Exception)
        {
            return fallback;
        }
    }
}
