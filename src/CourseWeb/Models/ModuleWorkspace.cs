namespace CourseWeb.Models;

public enum WorksheetSectionKind
{
    Freeform,
    Status,
    Structured,
    DiagnosticScores,
    Table,
    Checklist,
    MultipleChoice,
    ShortAnswers,
    CompletionGate
}

public enum WorksheetFieldKind
{
    Text,
    TextArea,
    Code,
    Date,
    Select,
    Score,
    MultipleChoice,
    Checkbox
}

public sealed record WorksheetOption(
    string Value,
    string Label,
    string LabelHtml = "");

public sealed record WorksheetField(
    string Key,
    string Label,
    WorksheetFieldKind Kind,
    string PromptMarkdown = "",
    string PromptHtml = "",
    IReadOnlyList<WorksheetOption>? Options = null,
    int Rows = 3,
    string CodeLanguage = "",
    string Placeholder = "",
    string GroupKey = "",
    string GroupLabel = "",
    string TableColumn = "",
    bool IsRequired = true)
{
    public IReadOnlyList<WorksheetOption> Choices => Options ?? Array.Empty<WorksheetOption>();
}

public sealed record WorksheetSection(
    string Key,
    string Title,
    WorksheetSectionKind Kind,
    string PromptMarkdown,
    string PromptHtml,
    IReadOnlyList<WorksheetField> Fields)
{
    public bool HasFields => Fields.Count > 0;
}

public sealed record ModuleWorkspace(
    CourseModule Module,
    string LessonHtml,
    IReadOnlyList<WorksheetSection> Sections,
    Dictionary<string, string> Answers,
    DateTimeOffset? UpdatedAt);
