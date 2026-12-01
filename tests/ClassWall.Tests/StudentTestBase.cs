using ClassWall.Core;
using Xunit;

namespace ClassWall.Tests;

/// <summary>Shared helpers: the list of students to test, and a guard against infinite loops and crashes.</summary>
public abstract class StudentTestBase
{
    /// <summary>How long one call to a student's function may take before we assume an infinite loop.</summary>
    protected static readonly TimeSpan Timeout = TimeSpan.FromSeconds(3);

    /// <summary>One entry per discovered student (the class name), so every test runs once per student.</summary>
    public static TheoryData<string> Students()
    {
        var data = new TheoryData<string>();
        foreach (var type in StudentRegistry.StudentTypes)
        {
            data.Add(type.Name);
        }

        return data;
    }

    protected static IStudent Create(string className)
    {
        var type = StudentRegistry.StudentTypes.Single(t => t.Name == className);
        return StudentRegistry.Create(type);
    }

    /// <summary>Runs student code with a time limit and turns crashes into readable failures.</summary>
    protected static T Run<T>(Func<T> studentCode)
    {
        var task = Task.Run<(T Value, string Error)>(() =>
        {
            try
            {
                return (studentCode(), null);
            }
            catch (NotImplementedException)
            {
                return (default(T), "not implemented yet (it still throws NotImplementedException)");
            }
            catch (Exception ex)
            {
                return (default(T), $"your code crashed with {ex.GetType().Name}: {ex.Message}");
            }
        });

        if (!task.Wait(Timeout))
        {
            Assert.Fail($"Your code took longer than {Timeout.TotalSeconds} seconds. Is there an infinite loop?");
        }

        if (task.Result.Error != null)
        {
            Assert.Fail(task.Result.Error);
        }

        return task.Result.Value;
    }
}
