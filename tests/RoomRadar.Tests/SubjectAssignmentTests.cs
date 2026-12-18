using Room_Radar_App.Models;
using Room_Radar_App.Models.ViewModels;
using RoomRadar.Services;

namespace RoomRadar.Tests;

public class SubjectAssignmentTests
{
    [Fact]
    public void CourseCodeComp018IsWebDevelopment()
    {
        Assert.True(CourseCatalog.TrySubject("COMP-018", out var subject));
        Assert.Equal("Web Development", subject);
        Assert.Equal("COMP-018", CourseCatalog.CodeFor("Web Development"));
    }

    [Fact]
    public void UnknownCourseCodeIsRejected()
    {
        var result = PlaceholderFloorData.TryAddSchedule(new InstructorAddScheduleForm
        {
            Room = "S501",
            StartMinutes = 600,
            EndMinutes = 720,
            Section = "BSIT31D",
            CourseCode = "COMP-999",
            Subject = "Not a subject",
            Professor = "Prof. D. Reyes"
        });

        Assert.False(result.Ok);
    }

    [Fact]
    public void ProfessorOwnsOnlySubjectsOnTheirSchedule()
    {
        Assert.True(PlaceholderFloorData.OwnsSubject("Prof. D. Reyes", "BSIT31D", "Web Development"));
        Assert.False(PlaceholderFloorData.OwnsSubject("Prof. D. Reyes", "BSCS21N", "Algorithms"));
    }

    [Fact]
    public void BeadleCannotRequestAnUnassignedSubject()
    {
        var form = new BeadleDualRequestForm
        {
            AssignmentKey = PlaceholderFloorData.SubjectKey("BSCS21N", "Algorithms"),
            Opt1Date = "Fri, Dec 18",
            Opt1Room = "S501",
            Opt1StartMinutes = 480,
            Opt1EndMinutes = 540
        };

        var result = PlaceholderFloorData.TrySubmitBeadleRequest(form, "Maria Lopez · BSIT31D");

        Assert.False(result.Ok);
    }

    [Fact]
    public void ApprovedHandoverMovesTheRoleToTheClassmate()
    {
        var snapshot = PlaceholderFloorData.ExportJson();
        try
        {
            const string successor = "handover.test@iskolarngbayan.pup.edu.ph";
            var submitted = PlaceholderFloorData.TrySubmitBeadleHandover(
                successor,
                "Maria Lopez",
                PlaceholderFloorData.SubjectKey("BSIT31D", "Web Development"));
            Assert.True(submitted.Ok);

            var request = PlaceholderFloorData
                .BuildInstructorDashboard("Prof. D. Reyes", "inbox", null, null, null, null)
                .InboxRequests
                .First(item => item.HandoverEmail == successor);
            var approved = PlaceholderFloorData.TryApproveRequest(request.Id, 1);

            Assert.True(approved.Ok);
            var beadles = PlaceholderFloorData
                .BuildInstructorDashboard("Prof. D. Reyes", "beadles", null, null, null, null)
                .Beadles;
            Assert.DoesNotContain(beadles, item =>
                item.Email.Contains("maria.lopez", StringComparison.OrdinalIgnoreCase) &&
                item.Subject == "Web Development");
            Assert.Contains(beadles, item => item.Email == successor && item.Section == "BSIT31D" && item.Subject == "Web Development");
        }
        finally
        {
            PlaceholderFloorData.ImportJson(snapshot);
        }
    }

    [Fact]
    public void BeadleCannotHandTheRoleToThemselves()
    {
        var result = PlaceholderFloorData.TrySubmitBeadleHandover(
            "maria.lopez@iskolarngbayan.pup.edu.ph",
            "Maria Lopez",
            PlaceholderFloorData.SubjectKey("BSIT31D", "Web Development"));

        Assert.False(result.Ok);
    }

    [Fact]
    public void UnknownBeadleCannotBeRevoked()
    {
        var result = PlaceholderFloorData.TryRevokeBeadle(0);

        Assert.False(result.Ok);
    }

    [Fact]
    public void ProfessorBeadleListHidesOtherProfessorsSections()
    {
        var beadles = PlaceholderFloorData
            .BuildInstructorDashboard("Prof. D. Reyes", "beadles", null, null, null, null)
            .Beadles;

        Assert.Contains(beadles, item => item.Section == "BSIT31D" && item.Subject == "Web Development" && item.CourseCode == "COMP-018");
        Assert.DoesNotContain(beadles, item => item.Section == "BSCS21N");
        Assert.All(beadles, item => Assert.True(PlaceholderFloorData.OwnsSubject("Prof. D. Reyes", item.Section, item.Subject)));
    }

    [Fact]
    public void ProfessorCannotRemoveAnotherProfessorsBeadle()
    {
        var result = PlaceholderFloorData.TryRemoveBeadle(2, "Prof. D. Reyes");

        Assert.False(result.Ok);
    }
}
