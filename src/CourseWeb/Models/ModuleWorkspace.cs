namespace CourseWeb.Models;

public sealed record WorksheetSection(
    string Key,
    string Title,
    string PromptMarkdown,
    string PromptHtml);

public sealed record ModuleWorkspace(
    CourseModule Module,
    string LessonHtml,
    IReadOnlyList<WorksheetSection> Sections,
    Dictionary<string, string> Answers,
    DateTimeOffset? UpdatedAt);

