using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using CourseWeb.Models;
using Markdig;

namespace CourseWeb.Services;

public sealed partial class CourseRepository
{
    private readonly string _courseRoot;
    private readonly MarkdownPipeline _markdownPipeline;
    private readonly JsonSerializerOptions _jsonOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true
    };

    public CourseRepository(IWebHostEnvironment environment, IConfiguration configuration)
    {
        var configuredRoot = configuration["CourseRoot"];
        _courseRoot = string.IsNullOrWhiteSpace(configuredRoot)
            ? Path.GetFullPath(Path.Combine(environment.ContentRootPath, "..", ".."))
            : Path.GetFullPath(configuredRoot);

        _markdownPipeline = new MarkdownPipelineBuilder()
            .UseAdvancedExtensions()
            .Build();
    }

    public string CourseRoot => _courseRoot;

    public async Task<IReadOnlyList<CourseModule>> GetModulesAsync(CancellationToken cancellationToken = default)
    {
        var modulePaths = Directory
            .EnumerateFiles(_courseRoot, "module-*.md", SearchOption.TopDirectoryOnly)
            .OrderBy(path => ExtractModuleNumber(Path.GetFileName(path)))
            .ToArray();

        var modules = new List<CourseModule>(modulePaths.Length);

        foreach (var path in modulePaths)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var id = ExtractModuleId(Path.GetFileName(path));
            var number = id.PadLeft(2, '0');
            var markdown = await File.ReadAllTextAsync(path, cancellationToken);
            var title = ExtractTitle(markdown);
            var workTemplatePath = FindWorkTemplatePath(number);
            var sections = workTemplatePath is null
                ? []
                : ParseWorksheetSections(await File.ReadAllTextAsync(workTemplatePath, cancellationToken), markdown);
            var answerPath = GetAnswerPath(number);
            var answers = await ReadAnswerFileAsync(number, answerPath, cancellationToken);
            var answerableKeys = GetAnswerableKeys(sections).ToArray();
            var answeredCount = answerableKeys.Count(key => HasAnswer(answers.Answers, key));

            modules.Add(new CourseModule(
                id,
                number,
                title,
                path,
                workTemplatePath,
                answerPath,
                answerableKeys.Length,
                answeredCount));
        }

        return modules;
    }

    public async Task<ModuleWorkspace?> GetWorkspaceAsync(string number, CancellationToken cancellationToken = default)
    {
        number = NormalizeNumber(number);
        var modules = await GetModulesAsync(cancellationToken);
        var module = modules.FirstOrDefault(item => item.Number == number);

        if (module is null)
        {
            return null;
        }

        var lessonMarkdown = await File.ReadAllTextAsync(module.ModulePath, cancellationToken);
        var lessonHtml = Markdown.ToHtml(lessonMarkdown, _markdownPipeline);

        var sections = module.WorkTemplatePath is null
            ? []
            : ParseWorksheetSections(await File.ReadAllTextAsync(module.WorkTemplatePath, cancellationToken), lessonMarkdown);

        var answerFile = await ReadAnswerFileAsync(number, module.AnswerPath, cancellationToken);

        return new ModuleWorkspace(
            module,
            lessonHtml,
            sections,
            answerFile.Answers,
            answerFile.UpdatedAt == default ? null : answerFile.UpdatedAt);
    }

    public async Task SaveAnswersAsync(string number, IDictionary<string, string> answers, CancellationToken cancellationToken = default)
    {
        number = NormalizeNumber(number);
        var answerPath = GetAnswerPath(number);
        Directory.CreateDirectory(Path.GetDirectoryName(answerPath)!);

        var file = new AnswerFile
        {
            ModuleId = number,
            UpdatedAt = DateTimeOffset.UtcNow,
            Answers = answers
                .OrderBy(pair => pair.Key, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(pair => pair.Key, pair => pair.Value ?? "", StringComparer.OrdinalIgnoreCase)
        };

        await using var stream = File.Create(answerPath);
        await JsonSerializer.SerializeAsync(stream, file, _jsonOptions, cancellationToken);
    }

    public string RenderAnswersMarkdown(ModuleWorkspace workspace)
    {
        var writer = new StringWriter();
        writer.WriteLine($"# Module {workspace.Module.Number} Answers: {workspace.Module.Title}");
        writer.WriteLine();
        writer.WriteLine($"Updated: {DateTimeOffset.Now:yyyy-MM-dd HH:mm}");
        writer.WriteLine();

        foreach (var section in workspace.Sections)
        {
            writer.WriteLine($"## {section.Title}");
            writer.WriteLine();

            if (section.HasFields)
            {
                WriteStructuredSectionAnswers(writer, section, workspace.Answers);
                writer.WriteLine();
                continue;
            }

            if (workspace.Answers.TryGetValue(section.Key, out var answer) && !string.IsNullOrWhiteSpace(answer))
            {
                writer.WriteLine(answer.Trim());
            }
            else
            {
                writer.WriteLine("_No answer yet._");
            }

            writer.WriteLine();
        }

        return writer.ToString();
    }

    private static void WriteStructuredSectionAnswers(
        StringWriter writer,
        WorksheetSection section,
        IReadOnlyDictionary<string, string> answers)
    {
        foreach (var field in section.Fields)
        {
            answers.TryGetValue(field.Key, out var answer);
            answer = answer?.Trim() ?? "";

            if (field.Kind == WorksheetFieldKind.Checkbox)
            {
                var marker = string.Equals(answer, "true", StringComparison.OrdinalIgnoreCase) ? "x" : " ";
                writer.WriteLine($"- [{marker}] {field.Label}");
                continue;
            }

            if (field.Kind is WorksheetFieldKind.Code)
            {
                writer.WriteLine($"### {field.Label}");
                writer.WriteLine();
                writer.WriteLine($"```{field.CodeLanguage}".TrimEnd());
                writer.WriteLine(string.IsNullOrWhiteSpace(answer) ? "" : answer);
                writer.WriteLine("```");
                writer.WriteLine();
                continue;
            }

            if (field.Kind is WorksheetFieldKind.TextArea or WorksheetFieldKind.MultipleChoice)
            {
                writer.WriteLine($"### {field.Label}");
                writer.WriteLine();
                writer.WriteLine(string.IsNullOrWhiteSpace(answer) ? "_No answer yet._" : answer);
                writer.WriteLine();
                continue;
            }

            writer.WriteLine($"- **{field.Label}:** {(string.IsNullOrWhiteSpace(answer) ? "_No answer yet._" : answer)}");
        }
    }

    private string? FindWorkTemplatePath(string number)
    {
        var workRoot = Path.Combine(_courseRoot, "work");
        if (!Directory.Exists(workRoot))
        {
            return null;
        }

        return Directory
            .EnumerateFiles(workRoot, $"module-{number}-*-work.md", SearchOption.TopDirectoryOnly)
            .OrderBy(path => path)
            .FirstOrDefault();
    }

    private string GetAnswerPath(string number)
    {
        return Path.Combine(_courseRoot, "work", "answers", $"module-{number}.json");
    }

    private async Task<AnswerFile> ReadAnswerFileAsync(string number, string answerPath, CancellationToken cancellationToken)
    {
        if (!File.Exists(answerPath))
        {
            return new AnswerFile { ModuleId = number, Answers = [] };
        }

        await using var stream = File.OpenRead(answerPath);
        var file = await JsonSerializer.DeserializeAsync<AnswerFile>(stream, _jsonOptions, cancellationToken);
        return file ?? new AnswerFile { ModuleId = number, Answers = [] };
    }

    private sealed record MultipleChoiceItem(
        int Number,
        string Question,
        IReadOnlyList<WorksheetOption> Options);

    private IReadOnlyList<WorksheetSection> ParseWorksheetSections(string markdown, string lessonMarkdown)
    {
        var matches = H2Regex().Matches(markdown);
        if (matches.Count == 0)
        {
            return [BuildCompletionGateSection()];
        }

        var sections = new List<WorksheetSection>(matches.Count + 1);

        for (var i = 0; i < matches.Count; i++)
        {
            var current = matches[i];
            var nextStart = i + 1 < matches.Count ? matches[i + 1].Index : markdown.Length;
            var title = current.Groups["title"].Value.Trim();
            var contentStart = current.Index + current.Length;
            var promptMarkdown = markdown[contentStart..nextStart].Trim();

            sections.Add(BuildWorksheetSection(Slug(title), title, promptMarkdown, lessonMarkdown));
        }

        sections.Add(BuildCompletionGateSection());
        return sections;
    }

    private WorksheetSection BuildWorksheetSection(
        string sectionKey,
        string title,
        string promptMarkdown,
        string lessonMarkdown)
    {
        var normalizedTitle = title.ToLowerInvariant();
        IReadOnlyList<WorksheetField> fields = [];
        var kind = WorksheetSectionKind.Freeform;

        if (normalizedTitle == "status")
        {
            kind = WorksheetSectionKind.Status;
            fields = BuildStatusFields(sectionKey);
        }
        else if (normalizedTitle.Contains("multiple-choice") || normalizedTitle.Contains("multiple choice"))
        {
            kind = WorksheetSectionKind.MultipleChoice;
            fields = BuildMultipleChoiceFields(sectionKey, promptMarkdown, lessonMarkdown);
        }
        else if (LooksLikeChecklist(promptMarkdown))
        {
            kind = WorksheetSectionKind.Checklist;
            fields = BuildChecklistFields(sectionKey, promptMarkdown);
        }
        else if (normalizedTitle.Contains("short answer") || LooksLikeNumberedPromptSet(promptMarkdown))
        {
            kind = WorksheetSectionKind.ShortAnswers;
            fields = BuildNumberedAnswerFields(sectionKey, promptMarkdown);
        }
        else
        {
            fields = BuildStructuredFields(sectionKey, title, promptMarkdown);
            if (fields.Count > 0)
            {
                kind = WorksheetSectionKind.Structured;
            }
        }

        var displayPromptMarkdown = fields.Count == 0 ? promptMarkdown : "";
        return new WorksheetSection(
            sectionKey,
            title,
            kind,
            displayPromptMarkdown,
            string.IsNullOrWhiteSpace(displayPromptMarkdown) ? "" : Markdown.ToHtml(displayPromptMarkdown, _markdownPipeline),
            fields);
    }

    private WorksheetSection BuildCompletionGateSection()
    {
        const string sectionKey = "module-completion-gate";
        var fields = new List<WorksheetField>
        {
            new(
                $"{sectionKey}.can-explain",
                "I can explain the core concept without reading the module",
                WorksheetFieldKind.Checkbox),
            new(
                $"{sectionKey}.artifact-produced",
                "I produced the required lab or portfolio artifact",
                WorksheetFieldKind.Checkbox),
            new(
                $"{sectionKey}.evidence-saved",
                "I saved commands, outputs, paths, or evaluation evidence",
                WorksheetFieldKind.Checkbox),
            new(
                $"{sectionKey}.tests-run",
                "I ran the relevant tests or validation checks",
                WorksheetFieldKind.Checkbox),
            new(
                $"{sectionKey}.ready",
                "Ready for next module",
                WorksheetFieldKind.Select,
                Options:
                [
                    new("not-yet", "Not yet"),
                    new("ready", "Ready"),
                    new("review-later", "Ready, but revisit later")
                ]),
            new(
                $"{sectionKey}.next-improvement",
                "Next improvement",
                WorksheetFieldKind.TextArea,
                Rows: 4,
                IsRequired: false)
        };

        return new WorksheetSection(
            sectionKey,
            "Module Completion Gate",
            WorksheetSectionKind.CompletionGate,
            "",
            "",
            fields);
    }

    private static IReadOnlyList<WorksheetField> BuildStatusFields(string sectionKey)
    {
        return
        [
            new(
                $"{sectionKey}.state",
                "Status",
                WorksheetFieldKind.Select,
                Options:
                [
                    new("not-started", "Not started"),
                    new("in-progress", "In progress"),
                    new("submitted", "Submitted"),
                    new("needs-review", "Needs review"),
                    new("complete", "Complete")
                ]),
            new($"{sectionKey}.date-started", "Date started", WorksheetFieldKind.Date),
            new($"{sectionKey}.date-completed", "Date completed", WorksheetFieldKind.Date),
            new(
                $"{sectionKey}.self-score",
                "Self-score",
                WorksheetFieldKind.Score,
                Options:
                [
                    new("1", "Followed along"),
                    new("2", "Completed with help"),
                    new("3", "Can explain the main idea"),
                    new("4", "Can modify independently"),
                    new("5", "Can teach or reuse")
                ]),
            new(
                $"{sectionKey}.confidence",
                "Confidence",
                WorksheetFieldKind.Select,
                Options:
                [
                    new("low", "Low"),
                    new("medium", "Medium"),
                    new("high", "High")
                ])
        ];
    }

    private IReadOnlyList<WorksheetField> BuildMultipleChoiceFields(
        string sectionKey,
        string promptMarkdown,
        string lessonMarkdown)
    {
        var lessonQuestions = ExtractMultipleChoiceItems(lessonMarkdown).ToDictionary(
            question => question.Number,
            question => question);
        var promptNumbers = NumberedAnyLineRegex()
            .Matches(promptMarkdown)
            .Select(match => int.Parse(match.Groups["number"].Value))
            .Distinct()
            .Order()
            .ToArray();
        var numbers = promptNumbers.Length > 0
            ? promptNumbers
            : lessonQuestions.Keys.Order().ToArray();

        if (numbers.Length == 0)
        {
            return [];
        }

        var fields = new List<WorksheetField>(numbers.Length);
        foreach (var number in numbers)
        {
            var hasLessonQuestion = lessonQuestions.TryGetValue(number, out var lessonQuestion);
            var question = hasLessonQuestion ? lessonQuestion!.Question : $"Question {number}";
            var options = hasLessonQuestion && lessonQuestion!.Options.Count > 0
                ? lessonQuestion.Options
                : DefaultMultipleChoiceOptions();

            fields.Add(new WorksheetField(
                $"{sectionKey}.q{number}",
                $"Question {number}",
                WorksheetFieldKind.MultipleChoice,
                question,
                InlineMarkdownToHtml(question),
                options,
                Rows: 1));
        }

        return fields;
    }

    private IReadOnlyList<MultipleChoiceItem> ExtractMultipleChoiceItems(string lessonMarkdown)
    {
        var heading = MultipleChoiceHeadingRegex().Match(lessonMarkdown);
        if (!heading.Success)
        {
            return [];
        }

        var start = heading.Index + heading.Length;
        var nextHeading = H2Regex().Match(lessonMarkdown, start);
        var end = nextHeading.Success ? nextHeading.Index : lessonMarkdown.Length;
        var multipleChoiceMarkdown = lessonMarkdown[start..end];
        var questionMatches = MultipleChoiceQuestionRegex().Matches(multipleChoiceMarkdown);
        if (questionMatches.Count == 0)
        {
            return [];
        }

        var questions = new List<MultipleChoiceItem>(questionMatches.Count);
        for (var i = 0; i < questionMatches.Count; i++)
        {
            var current = questionMatches[i];
            var nextStart = i + 1 < questionMatches.Count
                ? questionMatches[i + 1].Index
                : multipleChoiceMarkdown.Length;
            var questionText = current.Groups["question"].Value.Trim();
            var optionMarkdown = multipleChoiceMarkdown[(current.Index + current.Length)..nextStart];
            var options = MultipleChoiceOptionRegex()
                .Matches(optionMarkdown)
                .Select(match =>
                {
                    var value = match.Groups["letter"].Value.Trim();
                    var label = match.Groups["text"].Value.Trim();
                    return new WorksheetOption(value, label, InlineMarkdownToHtml(label));
                })
                .ToArray();

            questions.Add(new MultipleChoiceItem(
                int.Parse(current.Groups["number"].Value),
                questionText,
                options));
        }

        return questions;
    }

    private IReadOnlyList<WorksheetField> BuildChecklistFields(string sectionKey, string promptMarkdown)
    {
        return ChecklistItemRegex()
            .Matches(promptMarkdown)
            .Select((match, index) => new WorksheetField(
                $"{sectionKey}.item-{index + 1}",
                match.Groups["label"].Value.Trim(),
                WorksheetFieldKind.Checkbox))
            .ToArray();
    }

    private IReadOnlyList<WorksheetField> BuildNumberedAnswerFields(string sectionKey, string promptMarkdown)
    {
        return NumberedPromptRegex()
            .Matches(promptMarkdown)
            .Select(match =>
            {
                var number = match.Groups["number"].Value;
                var prompt = match.Groups["prompt"].Value.Trim().TrimEnd(':');
                return new WorksheetField(
                    $"{sectionKey}.q{number}",
                    $"{number}. {prompt}",
                    WorksheetFieldKind.TextArea,
                    Rows: 4);
            })
            .ToArray();
    }

    private IReadOnlyList<WorksheetField> BuildStructuredFields(string sectionKey, string title, string promptMarkdown)
    {
        var normalized = promptMarkdown.Replace("\r\n", "\n");
        var lines = normalized.Split('\n');
        var fields = new List<WorksheetField>();
        var usedKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        string? pendingLabel = null;
        var autoCodeIndex = 1;

        void AddField(string label, WorksheetFieldKind kind, string codeLanguage = "", int rows = 3)
        {
            var key = UniqueFieldKey($"{sectionKey}.{Slug(label)}", usedKeys);
            fields.Add(new WorksheetField(
                key,
                label,
                kind,
                Rows: rows,
                CodeLanguage: codeLanguage));
        }

        void FlushPending()
        {
            if (string.IsNullOrWhiteSpace(pendingLabel))
            {
                return;
            }

            AddField(pendingLabel, InferFieldKind(title, pendingLabel), rows: InferRows(title, pendingLabel));
            pendingLabel = null;
        }

        for (var i = 0; i < lines.Length; i++)
        {
            var rawLine = lines[i];
            var line = rawLine.Trim();
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            if (line.StartsWith("```", StringComparison.Ordinal))
            {
                var language = line.Trim('`').Trim();
                var code = new StringBuilder();
                i++;
                while (i < lines.Length && !lines[i].TrimStart().StartsWith("```", StringComparison.Ordinal))
                {
                    code.AppendLine(lines[i]);
                    i++;
                }

                var label = pendingLabel;
                if (string.IsNullOrWhiteSpace(label))
                {
                    label = fields.Any(field => field.Kind == WorksheetFieldKind.Code)
                        ? $"{title} {autoCodeIndex++}"
                        : title;
                }

                AddField(label, WorksheetFieldKind.Code, language, EstimateCodeRows(code.ToString()));
                pendingLabel = null;
                continue;
            }

            var labelMatch = FieldLabelRegex().Match(rawLine);
            if (labelMatch.Success)
            {
                if (IsContainerLabel(pendingLabel) && rawLine.TrimStart().StartsWith("-", StringComparison.Ordinal))
                {
                    pendingLabel = null;
                }
                else
                {
                    FlushPending();
                }

                pendingLabel = CleanLabel(labelMatch.Groups["label"].Value);
            }
        }

        FlushPending();
        return fields;
    }

    private static IEnumerable<string> GetAnswerableKeys(IEnumerable<WorksheetSection> sections)
    {
        foreach (var section in sections)
        {
            if (!section.HasFields)
            {
                yield return section.Key;
                continue;
            }

            foreach (var field in section.Fields.Where(field => field.IsRequired))
            {
                yield return field.Key;
            }
        }
    }

    private static bool HasAnswer(IReadOnlyDictionary<string, string> answers, string key)
    {
        return answers.TryGetValue(key, out var value) &&
            !string.IsNullOrWhiteSpace(value) &&
            !string.Equals(value, "false", StringComparison.OrdinalIgnoreCase);
    }

    private static bool LooksLikeChecklist(string promptMarkdown)
    {
        return ChecklistItemRegex().IsMatch(promptMarkdown);
    }

    private static bool LooksLikeNumberedPromptSet(string promptMarkdown)
    {
        var matches = NumberedPromptRegex().Matches(promptMarkdown);
        return matches.Count >= 2;
    }

    private static WorksheetFieldKind InferFieldKind(string sectionTitle, string label)
    {
        var text = $"{sectionTitle} {label}".ToLowerInvariant();
        if (text.Contains("note") ||
            text.Contains("reason") ||
            text.Contains("risk") ||
            text.Contains("limitation") ||
            text.Contains("process") ||
            text.Contains("strategy") ||
            text.Contains("responsibilit") ||
            text.Contains("summary") ||
            text.Contains("output") ||
            text.Contains("evidence") ||
            text.Contains("command") ||
            text.Contains("script") ||
            text.Contains("claim") ||
            text.Contains("decision") ||
            text.Contains("controls"))
        {
            return WorksheetFieldKind.TextArea;
        }

        return WorksheetFieldKind.Text;
    }

    private static int InferRows(string sectionTitle, string label)
    {
        return InferFieldKind(sectionTitle, label) == WorksheetFieldKind.TextArea ? 4 : 1;
    }

    private static int EstimateCodeRows(string code)
    {
        var lines = string.IsNullOrWhiteSpace(code) ? 4 : code.Split('\n').Length + 1;
        return Math.Clamp(lines, 4, 12);
    }

    private static string CleanLabel(string label)
    {
        return label.Trim().TrimEnd(':').Trim();
    }

    private static bool IsContainerLabel(string? label)
    {
        return label is not null &&
            (label.Equals("Components", StringComparison.OrdinalIgnoreCase) ||
             label.EndsWith("checklist", StringComparison.OrdinalIgnoreCase));
    }

    private static string UniqueFieldKey(string baseKey, HashSet<string> usedKeys)
    {
        var key = baseKey;
        var index = 2;
        while (!usedKeys.Add(key))
        {
            key = $"{baseKey}-{index++}";
        }

        return key;
    }

    private static IReadOnlyList<WorksheetOption> DefaultMultipleChoiceOptions()
    {
        return
        [
            new("A", "A"),
            new("B", "B"),
            new("C", "C"),
            new("D", "D"),
            new("E", "E")
        ];
    }

    private string InlineMarkdownToHtml(string markdown)
    {
        var html = Markdown.ToHtml(markdown, _markdownPipeline).Trim();
        return html.StartsWith("<p>", StringComparison.OrdinalIgnoreCase) &&
            html.EndsWith("</p>", StringComparison.OrdinalIgnoreCase)
            ? html[3..^4]
            : html;
    }

    private static string ExtractModuleId(string fileName)
    {
        var match = ModuleRegex().Match(fileName);
        return match.Success ? match.Groups["number"].Value : "00";
    }

    private static int ExtractModuleNumber(string fileName)
    {
        return int.TryParse(ExtractModuleId(fileName), out var number) ? number : 0;
    }

    private static string NormalizeNumber(string number)
    {
        return int.TryParse(number, out var parsed)
            ? parsed.ToString("00")
            : number.PadLeft(2, '0');
    }

    private static string ExtractTitle(string markdown)
    {
        var firstLine = markdown
            .Split(["\r\n", "\n"], StringSplitOptions.None)
            .FirstOrDefault(line => line.StartsWith("# ", StringComparison.Ordinal));

        return firstLine?.TrimStart('#', ' ').Trim() ?? "Untitled Module";
    }

    private static string Slug(string value)
    {
        var lower = value.Trim().ToLowerInvariant();
        var slug = SlugUnsafeRegex().Replace(lower, "-");
        slug = DuplicateDashRegex().Replace(slug, "-").Trim('-');
        return string.IsNullOrWhiteSpace(slug) ? "section" : slug;
    }

    [GeneratedRegex(@"module-(?<number>\d{2})-", RegexOptions.IgnoreCase)]
    private static partial Regex ModuleRegex();

    [GeneratedRegex(@"^## (?<title>.+)$", RegexOptions.Multiline)]
    private static partial Regex H2Regex();

    [GeneratedRegex(@"^##\s+Multiple-Choice Assessment\s*$", RegexOptions.IgnoreCase | RegexOptions.Multiline)]
    private static partial Regex MultipleChoiceHeadingRegex();

    [GeneratedRegex(@"^###\s+(?<number>\d+)\.\s+(?<question>.+)$", RegexOptions.Multiline)]
    private static partial Regex MultipleChoiceQuestionRegex();

    [GeneratedRegex(@"^(?<letter>[A-E])\.\s+(?<text>.+)$", RegexOptions.Multiline)]
    private static partial Regex MultipleChoiceOptionRegex();

    [GeneratedRegex(@"^\s*-\s+\[[ xX]\]\s+(?<label>.+)$", RegexOptions.Multiline)]
    private static partial Regex ChecklistItemRegex();

    [GeneratedRegex(@"^\s*(?<number>\d+)\.\s*(?<prompt>.+\S)\s*$", RegexOptions.Multiline)]
    private static partial Regex NumberedPromptRegex();

    [GeneratedRegex(@"^\s*(?<number>\d+)\.\s*$", RegexOptions.Multiline)]
    private static partial Regex NumberedAnyLineRegex();

    [GeneratedRegex(@"^\s*(?:[-*]\s+)?(?:\d+\.\s*)?(?<label>[^:#`|\[\]\r\n][^:`|\[\]\r\n]{0,90}):\s*$")]
    private static partial Regex FieldLabelRegex();

    [GeneratedRegex(@"[^a-z0-9]+")]
    private static partial Regex SlugUnsafeRegex();

    [GeneratedRegex(@"-+")]
    private static partial Regex DuplicateDashRegex();
}
