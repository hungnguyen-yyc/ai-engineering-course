namespace CourseWeb.Models;

public sealed class AnswerFile
{
    public string ModuleId { get; set; } = "";

    public DateTimeOffset UpdatedAt { get; set; }

    public Dictionary<string, string> Answers { get; set; } = [];
}

