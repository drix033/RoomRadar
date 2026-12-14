namespace RoomRadar.Services;

public static class CourseCatalog
{
    private static readonly (string Code, string Subject)[] Courses =
    [
        ("COMP-011", "Introduction to Computing"),
        ("COMP-012", "Computer Programming 1"),
        ("COMP-013", "Data Structures"),
        ("COMP-014", "Discrete Structures"),
        ("COMP-015", "Discrete Mathematics"),
        ("COMP-016", "Database Systems"),
        ("COMP-017", "Algorithms"),
        ("COMP-018", "Web Development"),
        ("COMP-019", "Operating Systems"),
        ("COMP-020", "Information Assurance"),
        ("COMP-021", "Capstone Project 2"),
        ("COMP-022", "Software Engineering"),
        ("COMP-023", "Web Systems and Technologies"),
        ("COMP-024", "Web Development (Makeup)")
    ];

    public static IReadOnlyList<(string Code, string Subject)> All => Courses;

    public static bool TrySubject(string? code, out string subject)
    {
        var match = Find(code);
        subject = match?.Subject ?? string.Empty;
        return match is not null;
    }

    public static string? CodeFor(string? subject)
    {
        if (string.IsNullOrWhiteSpace(subject)) return null;
        foreach (var course in Courses)
        {
            if (string.Equals(course.Subject, subject.Trim(), StringComparison.OrdinalIgnoreCase))
                return course.Code;
        }

        return null;
    }

    private static (string Code, string Subject)? Find(string? code)
    {
        if (string.IsNullOrWhiteSpace(code)) return null;
        foreach (var course in Courses)
        {
            if (string.Equals(course.Code, code.Trim(), StringComparison.OrdinalIgnoreCase))
                return course;
        }

        return null;
    }
}
