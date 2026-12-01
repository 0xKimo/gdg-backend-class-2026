using ClassWall.Core;
using Xunit;

namespace ClassWall.Tests;

public class RegistryTests
{
    [Fact]
    public void Registry_finds_the_sample_students()
    {
        var names = StudentRegistry.StudentTypes.Select(t => t.Name).ToList();

        Assert.Contains("SampleAda", names);
        Assert.Contains("SampleLinus", names);
    }

    [Fact]
    public void Registry_ignores_the_template()
    {
        Assert.DoesNotContain(StudentRegistry.StudentTypes, t => t.Name.StartsWith('_'));
    }

    [Fact]
    public void Every_student_has_embedded_source_code()
    {
        foreach (var type in StudentRegistry.StudentTypes)
        {
            var source = StudentRegistry.GetSourceCode(type);
            Assert.False(string.IsNullOrWhiteSpace(source), $"No source found for {type.Name}. File name must equal class name.");
            Assert.Contains($"class {type.Name}", source);
        }
    }

    [Theory]
    [InlineData("ada", "ada")]
    [InlineData("Ada-Lovelace", "Ada_Lovelace")]
    [InlineData("9lives", "U9lives")]
    public void ExpectedClassName_follows_the_convention(string username, string expected)
    {
        Assert.Equal(expected, StudentRegistry.ExpectedClassName(username));
    }
}
