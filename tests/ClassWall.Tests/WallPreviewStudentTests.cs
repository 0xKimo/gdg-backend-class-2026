using ClassWall.Web;
using Xunit;

namespace ClassWall.Tests;

/// <summary>
/// The wall calls every student's code once when it opens. If one student's code never finishes,
/// the whole wall freezes for everybody, so each student's preview must build within the time limit.
/// </summary>
public class WallPreviewStudentTests : StudentTestBase
{
    [Theory]
    [MemberData(nameof(Students))]
    public void Your_box_on_the_wall_builds_quickly_with_every_function_working(string student)
    {
        var entry = WallEntry.LoadAll().Single(e => e.Type.Name == student);

        var preview = Run(() => WallPreview.Build(entry));

        Assert.Equal("6/6 working", preview.Summary);
    }
}
