using ClassWall.Core;
using Xunit;

namespace ClassWall.Tests;

/// <summary>The lab part: your Name, GitHubUsername and Bio.</summary>
public class ProfileTests : StudentTestBase
{
    [Theory]
    [MemberData(nameof(Students))]
    public void Name_is_filled_in(string className)
    {
        var name = Run(() => Create(className).Name);

        Assert.False(string.IsNullOrWhiteSpace(name), "Name is empty. Fill in your name.");
        Assert.True(name.Length <= 50, $"Name is {name.Length} characters; the maximum is 50.");
    }

    [Theory]
    [MemberData(nameof(Students))]
    public void Bio_is_filled_in_and_short(string className)
    {
        var bio = Run(() => Create(className).Bio);

        Assert.False(string.IsNullOrWhiteSpace(bio), "Bio is empty. Write one line about yourself.");
        Assert.True(bio.Length <= 140, $"Bio is {bio.Length} characters; the maximum is 140.");
    }

    [Theory]
    [MemberData(nameof(Students))]
    public void GitHubUsername_is_valid(string className)
    {
        var username = Run(() => Create(className).GitHubUsername);

        Assert.False(string.IsNullOrWhiteSpace(username), "GitHubUsername is empty. Fill in your GitHub username.");
        Assert.True(StudentRegistry.IsValidGitHubUsername(username), $"\"{username}\" is not a valid GitHub username.");
    }

    [Theory]
    [MemberData(nameof(Students))]
    public void GitHubUsername_matches_the_class_name(string className)
    {
        var username = Run(() => Create(className).GitHubUsername);
        var expected = StudentRegistry.ExpectedClassName(username);

        Assert.True(
            string.Equals(expected, className, StringComparison.OrdinalIgnoreCase),
            $"Username \"{username}\" needs class and file name \"{expected}\" (capital first letter is fine), but the class is \"{className}\".");
    }

    [Fact]
    public void Usernames_are_unique()
    {
        var usernames = StudentRegistry.CreateAll().Select(s => s.GitHubUsername.ToLowerInvariant()).ToList();

        Assert.Equal(usernames.Count, usernames.Distinct().Count());
    }
}
