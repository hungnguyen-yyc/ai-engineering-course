namespace CourseWeb.Models;

public sealed record CourseModule(
    string Id,
    string Number,
    string Title,
    string ModulePath,
    string? WorkTemplatePath,
    string AnswerPath,
    int SectionCount,
    int AnsweredCount)
{
    public int ProgressPercent => SectionCount == 0
        ? 0
        : (int)Math.Round(AnsweredCount * 100.0 / SectionCount);
}

