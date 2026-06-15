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
        if (section.Kind == WorksheetSectionKind.Table)
        {
            WriteTableSectionAnswers(writer, section, answers);
            return;
        }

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

    private static void WriteTableSectionAnswers(
        StringWriter writer,
        WorksheetSection section,
        IReadOnlyDictionary<string, string> answers)
    {
        var fields = section.Fields
            .Where(field => !string.IsNullOrWhiteSpace(field.GroupKey))
            .ToArray();
        if (fields.Length == 0)
        {
            writer.WriteLine("_No answer yet._");
            return;
        }

        var rowHeader = string.IsNullOrWhiteSpace(fields[0].PromptMarkdown)
            ? "Row"
            : fields[0].PromptMarkdown;
        var columns = fields
            .Select(field => field.TableColumn)
            .Where(column => !string.IsNullOrWhiteSpace(column))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();

        writer.WriteLine("| " + string.Join(" | ", new[] { rowHeader }.Concat(columns).Select(EscapeTableCell)) + " |");
        writer.WriteLine("| " + string.Join(" | ", Enumerable.Repeat("---", columns.Length + 1)) + " |");

        foreach (var row in fields.GroupBy(field => field.GroupKey))
        {
            var rowLabel = row.FirstOrDefault()?.GroupLabel ?? row.Key;
            var cells = new List<string> { rowLabel };

            foreach (var column in columns)
            {
                var field = row.FirstOrDefault(item => string.Equals(item.TableColumn, column, StringComparison.OrdinalIgnoreCase));
                if (field is null || !answers.TryGetValue(field.Key, out var answer) || string.IsNullOrWhiteSpace(answer))
                {
                    cells.Add("_No answer yet._");
                    continue;
                }

                cells.Add(answer.Trim());
            }

            writer.WriteLine("| " + string.Join(" | ", cells.Select(EscapeTableCell)) + " |");
        }

        var extraFields = section.Fields
            .Where(field => string.IsNullOrWhiteSpace(field.GroupKey))
            .ToArray();
        if (extraFields.Length == 0)
        {
            return;
        }

        writer.WriteLine();
        foreach (var field in extraFields)
        {
            answers.TryGetValue(field.Key, out var answer);
            answer = answer?.Trim() ?? "";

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

            if (field.Kind is WorksheetFieldKind.TextArea)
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
        else if (normalizedTitle == "diagnostic scores")
        {
            kind = WorksheetSectionKind.DiagnosticScores;
            fields = BuildDiagnosticScoreFields(sectionKey, promptMarkdown);
        }
        else if (normalizedTitle == "ready to start?")
        {
            kind = WorksheetSectionKind.Structured;
            fields = BuildReadyToStartFields(sectionKey);
        }
        else if (normalizedTitle == "review plan")
        {
            kind = WorksheetSectionKind.Structured;
            fields = BuildReviewPlanFields(sectionKey);
        }
        else if (normalizedTitle == "product map")
        {
            kind = WorksheetSectionKind.Structured;
            fields = BuildProductMapFields(sectionKey);
        }
        else if (normalizedTitle.StartsWith("capstone milestone", StringComparison.Ordinal))
        {
            kind = WorksheetSectionKind.Structured;
            fields = BuildCapstoneMilestoneFields(sectionKey);
        }
        else if (normalizedTitle == "evidence")
        {
            kind = WorksheetSectionKind.Structured;
            fields = BuildEvidenceFields(sectionKey);
        }
        else if (normalizedTitle.Contains("multiple-choice") || normalizedTitle.Contains("multiple choice"))
        {
            kind = WorksheetSectionKind.MultipleChoice;
            fields = BuildMultipleChoiceFields(sectionKey, promptMarkdown, lessonMarkdown);
        }
        else if (LooksLikeMarkdownTable(promptMarkdown))
        {
            kind = WorksheetSectionKind.Table;
            fields = BuildMarkdownTableFields(sectionKey, title, promptMarkdown);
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

    private IReadOnlyList<WorksheetField> BuildDiagnosticScoreFields(string sectionKey, string promptMarkdown)
    {
        var rows = MarkdownTableRowRegex()
            .Matches(promptMarkdown)
            .Select(match => match.Groups["area"].Value.Trim())
            .Where(area =>
                !string.IsNullOrWhiteSpace(area) &&
                !area.Equals("Area", StringComparison.OrdinalIgnoreCase) &&
                !area.StartsWith("---", StringComparison.Ordinal))
            .ToArray();

        if (rows.Length == 0)
        {
            rows =
            [
                "C# records, interfaces, DTOs",
                "Async / CancellationToken",
                ".NET CLI",
                "ASP.NET Core basics",
                "Worker Service basics",
                "xUnit testing",
                "JSON / CSV parsing",
                "SQL basics",
                "Probability / metrics",
                "Statistics / train-test split",
                "Vectors / cosine similarity",
                "Security / PII / secrets",
                "Git basics"
            ];
        }

        var fields = new List<WorksheetField>(rows.Length * 2);
        foreach (var area in rows)
        {
            var key = Slug(area);
            fields.Add(new WorksheetField(
                $"{sectionKey}.{key}.score",
                area,
                WorksheetFieldKind.Select,
                Options: DiagnosticScoreOptions()));
            fields.Add(new WorksheetField(
                $"{sectionKey}.{key}.notes",
                $"{area} notes",
                WorksheetFieldKind.Text,
                IsRequired: false));
        }

        return fields;
    }

    private static IReadOnlyList<WorksheetField> BuildReadyToStartFields(string sectionKey)
    {
        return
        [
            new(
                $"{sectionKey}.decision",
                "Decision",
                WorksheetFieldKind.Select,
                Options:
                [
                    new("start-module-1", "Start Module 1 now"),
                    new("start-with-review", "Start Module 1, but review weak spots alongside it"),
                    new("pause-for-prereqs", "Pause and strengthen prerequisites first")
                ]),
            new(
                $"{sectionKey}.reason",
                "Reason",
                WorksheetFieldKind.TextArea,
                Rows: 4),
            new(
                $"{sectionKey}.first-review-target",
                "First review target",
                WorksheetFieldKind.Text,
                IsRequired: false)
        ];
    }

    private static IReadOnlyList<WorksheetField> BuildReviewPlanFields(string sectionKey)
    {
        return
        [
            new(
                $"{sectionKey}.low-score-areas",
                "Areas scored 0-1",
                WorksheetFieldKind.TextArea,
                Rows: 3,
                Placeholder: "Example: vectors, statistics, SQL joins"),
            new(
                $"{sectionKey}.first-review-topic",
                "First review topic",
                WorksheetFieldKind.Text,
                Placeholder: "Example: false positives / false negatives"),
            new(
                $"{sectionKey}.smallest-practice-task",
                "Smallest practice task",
                WorksheetFieldKind.TextArea,
                Rows: 3,
                Placeholder: "Example: write a tiny confusion-matrix explanation"),
            new(
                $"{sectionKey}.module-where-this-matters",
                "Module where this will matter",
                WorksheetFieldKind.Text,
                Placeholder: "Example: Module 04"),
            new(
                $"{sectionKey}.revisit-date",
                "When I will revisit this",
                WorksheetFieldKind.Date,
                IsRequired: false),
            new(
                $"{sectionKey}.done-when",
                "Done when",
                WorksheetFieldKind.TextArea,
                Rows: 3,
                Placeholder: "Example: I can explain TP, FP, TN, FN without notes")
        ];
    }

    private IReadOnlyList<WorksheetField> BuildProductMapFields(string sectionKey)
    {
        WorksheetField Field(
            string key,
            string label,
            WorksheetFieldKind kind,
            string hint,
            string placeholder,
            int rows = 3,
            bool isRequired = true)
        {
            return new WorksheetField(
                $"{sectionKey}.{key}",
                label,
                kind,
                PromptMarkdown: hint,
                PromptHtml: InlineMarkdownToHtml(hint),
                Rows: rows,
                Placeholder: placeholder,
                IsRequired: isRequired);
        }

        return
        [
            Field(
                "domain",
                "Domain/example I am using",
                WorksheetFieldKind.Text,
                "Pick one concrete example so the terms have somewhere to attach. You can use stock automation, support tickets, document Q&A, or another simple domain.",
                "Example: stock scanner, support ticket triage, course-notes Q&A",
                rows: 1),
            Field(
                "product-goal",
                "Product goal, in plain English",
                WorksheetFieldKind.TextArea,
                "Describe the useful outcome first. Do not worry about model type yet.",
                "Example: Help a user find the best trade setups faster.",
                rows: 3),
            Field(
                "user-problem",
                "User problem",
                WorksheetFieldKind.TextArea,
                "Name the pain, bottleneck, confusion, or risk the user has before AI enters the picture.",
                "Example: Too many scanner results to review manually.",
                rows: 3),
            Field(
                "ai-task-draft",
                "AI task draft",
                WorksheetFieldKind.TextArea,
                "Use this sentence frame: **Given** ___, **predict/generate** ___, **so the product can** ___. A rough answer is fine.",
                "Example: Given scanner snapshots, predict whether Target1 hits before StopLoss, so the product can rank candidates.",
                rows: 4),
            Field(
                "inputs-available-at-prediction-time",
                "Inputs available at prediction time",
                WorksheetFieldKind.TextArea,
                "Only list information the system truly has before the prediction or answer. This is where you start catching leakage.",
                "Example: current scanner snapshot, market regime, indicator values known at scan time.",
                rows: 4),
            Field(
                "features-or-context",
                "Features or context",
                WorksheetFieldKind.TextArea,
                "For classic ML, list feature columns. For LLM/RAG, list retrieved context or structured inputs.",
                "Example: MomentumQuality, WeeklyAligned, RiskRewardRatio, EarningsRiskFlag.",
                rows: 4),
            Field(
                "label-or-desired-output",
                "Label or desired output",
                WorksheetFieldKind.TextArea,
                "For supervised ML, this is the historical answer. For LLM/RAG, this is the output shape you expect.",
                "Example: Target1HitBeforeStopWithin10Days true/false.",
                rows: 3),
            Field(
                "prediction-or-generated-output",
                "Prediction or generated output",
                WorksheetFieldKind.TextArea,
                "This is what the model returns before the product decides what to do with it.",
                "Example: Probability that Target1 is reached before StopLoss.",
                rows: 3),
            Field(
                "decision-supported",
                "Decision supported",
                WorksheetFieldKind.TextArea,
                "Name the product action or human decision. Keep it separate from the model output.",
                "Example: Rank candidate higher/lower in the scanner; do not place an order.",
                rows: 3),
            Field(
                "feedback-signals",
                "Feedback signals",
                WorksheetFieldKind.TextArea,
                "What later evidence tells you whether the prediction or generated output was useful?",
                "Example: Target1 hit, StopLoss hit, P&L, user accepted/rejected.",
                rows: 3),
            Field(
                "evaluation-checks",
                "Evaluation checks",
                WorksheetFieldKind.TextArea,
                "Pick one to three ways you might measure quality. These can be imperfect first guesses.",
                "Example: precision, recall, calibration, profit simulation, groundedness.",
                rows: 3),
            Field(
                "safety-constraint",
                "Safety constraint",
                WorksheetFieldKind.TextArea,
                "Name one thing the system must not do, or one guardrail it must enforce.",
                "Example: Never place live orders from the AI score alone.",
                rows: 3),
            Field(
                "first-safe-ai-feature",
                "First safe AI feature",
                WorksheetFieldKind.TextArea,
                "Choose the smallest useful feature with low downside. Module 01 is about choosing a safe learning surface.",
                "Example: Rank scanner candidates for review only.",
                rows: 3),
            Field(
                "why-safe-enough",
                "Why this is safe enough to start",
                WorksheetFieldKind.TextArea,
                "Explain why a mistake is visible, reversible, or contained.",
                "Example: It only changes ranking for review; it does not trade or notify customers automatically.",
                rows: 3),
            Field(
                "unclear-or-assumptions",
                "What I am unsure about",
                WorksheetFieldKind.TextArea,
                "Use this to mark guesses instead of forcing fake confidence. Later modules will clean this up.",
                "Example: I am not sure which label is best yet.",
                rows: 3,
                isRequired: false)
        ];
    }

    private static IReadOnlyList<WorksheetField> BuildEvidenceFields(string sectionKey)
    {
        return
        [
            new(
                $"{sectionKey}.artifact-path",
                "Resource, artifact, or report path",
                WorksheetFieldKind.Text,
                Placeholder: "Example: reports/module-04-classifier.md or src/AiCourse.Tests/..."),
            new(
                $"{sectionKey}.commands-run",
                "Commands run (if any)",
                WorksheetFieldKind.Code,
                Rows: 5,
                CodeLanguage: "powershell",
                Placeholder: "Example: dotnet test",
                IsRequired: false),
            new(
                $"{sectionKey}.important-output",
                "Important output or notes",
                WorksheetFieldKind.Code,
                Rows: 5,
                CodeLanguage: "text",
                Placeholder: "Paste only the few lines that prove the result, not the full log.",
                IsRequired: false),
            new(
                $"{sectionKey}.what-this-proves",
                "What this proves",
                WorksheetFieldKind.TextArea,
                Rows: 4,
                Placeholder: "Explain what evidence this gives you about correctness, quality, or risk."),
            new(
                $"{sectionKey}.follow-up",
                "Follow-up",
                WorksheetFieldKind.TextArea,
                Rows: 3,
                Placeholder: "Any missing test, weak metric, or improvement to carry into the next module.",
                IsRequired: false)
        ];
    }

    private static IReadOnlyList<WorksheetField> BuildCapstoneMilestoneFields(string sectionKey)
    {
        return
        [
            new(
                $"{sectionKey}.saved-artifacts",
                "Saved artifacts",
                WorksheetFieldKind.TextArea,
                Rows: 4,
                Placeholder: "List paths to code, reports, datasets, screenshots, or notes produced in this milestone."),
            new(
                $"{sectionKey}.what-should-carry-forward",
                "What should carry forward",
                WorksheetFieldKind.TextArea,
                Rows: 4,
                Placeholder: "Name the decision, artifact, schema, metric, or constraint that later modules must reuse."),
            new(
                $"{sectionKey}.open-risk-or-decision",
                "Open risk or decision",
                WorksheetFieldKind.TextArea,
                Rows: 3,
                Placeholder: "Example: dataset still too small; threshold choice needs validation; tenant filter not tested."),
            new(
                $"{sectionKey}.next-action",
                "Next action",
                WorksheetFieldKind.Text,
                Placeholder: "Example: use this dataset contract in Module 04"),
            new(
                $"{sectionKey}.portfolio-note",
                "Portfolio note",
                WorksheetFieldKind.TextArea,
                Rows: 3,
                Placeholder: "One sentence you could reuse later in the final README.",
                IsRequired: false)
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

    private IReadOnlyList<WorksheetField> BuildMarkdownTableFields(string sectionKey, string title, string promptMarkdown)
    {
        if (!TryParseMarkdownTable(promptMarkdown, out var table))
        {
            return [];
        }

        var headers = table.Headers;
        IReadOnlyList<string[]> originalRows = table.Rows.Count == 0
            ? [Enumerable.Repeat("", headers.Count).ToArray()]
            : table.Rows;
        var isBlankTemplate = originalRows.All(row => row.All(string.IsNullOrWhiteSpace));
        IReadOnlyList<string[]> rows = originalRows;

        if (isBlankTemplate && rows.Count <= 1)
        {
            var rowCount = DefaultBlankTableRowCount(title);
            rows = Enumerable
                .Range(0, rowCount)
                .Select(_ => Enumerable.Repeat("", headers.Count).ToArray())
                .ToArray();
        }

        var fields = new List<WorksheetField>();
        var usedKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var rowHeader = "Row";
        var firstAnswerRowIndex = rows
            .Select((row, index) => new
            {
                Row = row,
                Index = index,
                Label = row.Length > 0 && !string.IsNullOrWhiteSpace(row[0])
                    ? row[0].Trim()
                    : $"Row {index + 1}"
            })
            .FirstOrDefault(item => !item.Label.StartsWith("Example", StringComparison.OrdinalIgnoreCase))
            ?.Index ?? 0;

        for (var rowIndex = 0; rowIndex < rows.Count; rowIndex++)
        {
            var row = rows[rowIndex];
            var hasStaticRowLabel = row.Length > 0 && !string.IsNullOrWhiteSpace(row[0]);
            var groupLabel = hasStaticRowLabel ? row[0].Trim() : $"Row {rowIndex + 1}";
            var groupKey = $"row-{rowIndex + 1}";
            var startColumn = hasStaticRowLabel ? 1 : 0;
            var rowIsExample = groupLabel.StartsWith("Example", StringComparison.OrdinalIgnoreCase);
            var rowHasContent = row.Any(cell => !string.IsNullOrWhiteSpace(cell));

            if (hasStaticRowLabel && headers.Count > 0)
            {
                rowHeader = headers[0];
            }

            for (var columnIndex = startColumn; columnIndex < headers.Count; columnIndex++)
            {
                var column = string.IsNullOrWhiteSpace(headers[columnIndex])
                    ? $"Column {columnIndex + 1}"
                    : headers[columnIndex].Trim();
                var kind = InferTableFieldKind(title, column);
                var key = UniqueFieldKey(
                    $"{sectionKey}.{Slug(groupLabel)}.{Slug(column)}",
                    usedKeys);
                var cellExample = columnIndex < row.Length ? row[columnIndex].Trim() : "";
                var isRequired = !rowIsExample && (rowIndex == firstAnswerRowIndex || rowHasContent);

                fields.Add(new WorksheetField(
                    key,
                    column,
                    kind,
                    PromptMarkdown: rowHeader,
                    Rows: kind == WorksheetFieldKind.TextArea ? 3 : 1,
                    Placeholder: !string.IsNullOrWhiteSpace(cellExample)
                        ? $"Example: {cellExample}"
                        : BuildTablePlaceholder(title, groupLabel, column),
                    GroupKey: groupKey,
                    GroupLabel: groupLabel,
                    TableColumn: column,
                    IsRequired: isRequired));
            }
        }

        fields.AddRange(BuildStructuredFields(sectionKey, title, promptMarkdown));
        return fields;
    }

    private sealed record MarkdownTable(
        IReadOnlyList<string> Headers,
        IReadOnlyList<string[]> Rows);

    private static bool TryParseMarkdownTable(string markdown, out MarkdownTable table)
    {
        var lines = markdown
            .Replace("\r\n", "\n", StringComparison.Ordinal)
            .Split('\n');

        table = new MarkdownTable([], []);

        for (var i = 0; i < lines.Length - 1; i++)
        {
            if (!IsMarkdownTableLine(lines[i]) || !IsMarkdownTableSeparator(lines[i + 1]))
            {
                continue;
            }

            var headers = ParseMarkdownTableCells(lines[i]);
            if (headers.Count == 0)
            {
                return false;
            }

            var rows = new List<string[]>();
            for (var rowIndex = i + 2; rowIndex < lines.Length; rowIndex++)
            {
                if (!IsMarkdownTableLine(lines[rowIndex]))
                {
                    break;
                }

                if (IsMarkdownTableSeparator(lines[rowIndex]))
                {
                    continue;
                }

                var cells = ParseMarkdownTableCells(lines[rowIndex]).ToArray();
                if (cells.Length < headers.Count)
                {
                    cells = cells.Concat(Enumerable.Repeat("", headers.Count - cells.Length)).ToArray();
                }

                if (cells.Length > headers.Count)
                {
                    cells = cells.Take(headers.Count).ToArray();
                }

                rows.Add(cells);
            }

            table = new MarkdownTable(headers, rows);
            return true;
        }

        return false;
    }

    private static IReadOnlyList<string> ParseMarkdownTableCells(string line)
    {
        var trimmed = line.Trim();
        if (trimmed.StartsWith("|", StringComparison.Ordinal))
        {
            trimmed = trimmed[1..];
        }

        if (trimmed.EndsWith("|", StringComparison.Ordinal))
        {
            trimmed = trimmed[..^1];
        }

        return trimmed
            .Split('|')
            .Select(cell => cell.Trim())
            .ToArray();
    }

    private static bool IsMarkdownTableLine(string line)
    {
        return line.TrimStart().StartsWith("|", StringComparison.Ordinal) &&
            line.TrimEnd().EndsWith("|", StringComparison.Ordinal);
    }

    private static bool IsMarkdownTableSeparator(string line)
    {
        if (!IsMarkdownTableLine(line))
        {
            return false;
        }

        return ParseMarkdownTableCells(line)
            .All(cell => TableSeparatorCellRegex().IsMatch(cell));
    }

    private static int DefaultBlankTableRowCount(string title)
    {
        var normalized = title.ToLowerInvariant();
        if (normalized.Contains("feature list"))
        {
            return 6;
        }

        if (normalized.Contains("eval matrix"))
        {
            return 5;
        }

        if (normalized.Contains("tool"))
        {
            return 4;
        }

        return 3;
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

        void AddField(
            string label,
            WorksheetFieldKind kind,
            string codeLanguage = "",
            int rows = 3,
            string placeholder = "")
        {
            var key = UniqueFieldKey($"{sectionKey}.{Slug(label)}", usedKeys);
            fields.Add(new WorksheetField(
                key,
                label,
                kind,
                Rows: rows,
                CodeLanguage: codeLanguage,
                Placeholder: string.IsNullOrWhiteSpace(placeholder)
                    ? BuildPlaceholder(title, label, kind)
                    : placeholder));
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

                var codeText = code.ToString().Trim();
                AddField(
                    label,
                    WorksheetFieldKind.Code,
                    language,
                    EstimateCodeRows(codeText),
                    codeText);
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

    private static bool LooksLikeMarkdownTable(string promptMarkdown)
    {
        return TryParseMarkdownTable(promptMarkdown, out _);
    }

    private static WorksheetFieldKind InferTableFieldKind(string sectionTitle, string column)
    {
        var text = $"{sectionTitle} {column}".ToLowerInvariant();
        if (text.Contains("definition") ||
            text.Contains("behavior") ||
            text.Contains("state") ||
            text.Contains("risk") ||
            text.Contains("notes") ||
            text.Contains("metrics") ||
            text.Contains("decision") ||
            text.Contains("abuse") ||
            text.Contains("control") ||
            text.Contains("test") ||
            text.Contains("signal") ||
            text.Contains("claim") ||
            text.Contains("citation") ||
            text.Contains("rule") ||
            text.Contains("result"))
        {
            return WorksheetFieldKind.TextArea;
        }

        return WorksheetFieldKind.Text;
    }

    private static string BuildPlaceholder(string sectionTitle, string label, WorksheetFieldKind kind)
    {
        var text = $"{sectionTitle} {label}".ToLowerInvariant();
        if (kind == WorksheetFieldKind.Code)
        {
            if (text.Contains("command") || text.Contains("run") || text.Contains("build") || text.Contains("test"))
            {
                return "Example: dotnet test";
            }

            if (text.Contains("output"))
            {
                return "Paste only the lines that prove the result.";
            }

            return "Paste a compact snippet, tree, JSON sample, or trace.";
        }

        if (text.Contains("artifact") || text.Contains("path") || text.Contains("report"))
        {
            return "Example: reports/module-04-classifier.md";
        }

        if (text.Contains("metric"))
        {
            return "Example: Precision=0.82, Recall=0.71, F1=0.76";
        }

        if (text.Contains("risk") || text.Contains("leakage"))
        {
            return "Name the concrete failure mode and how you checked it.";
        }

        if (text.Contains("decision"))
        {
            return "State the decision and the evidence behind it.";
        }

        if (text.Contains("carry forward"))
        {
            return "What later modules should reuse or remember.";
        }

        if (text.Contains("why"))
        {
            return "Explain the reasoning, not just the answer.";
        }

        return "";
    }

    private static string BuildTablePlaceholder(string sectionTitle, string rowLabel, string column)
    {
        var text = $"{sectionTitle} {column}".ToLowerInvariant();
        if (text.Contains("metric") || text.Contains("precision") || text.Contains("recall") || text.Contains("accuracy") ||
            text.Contains("value") || text.Contains("rows") || text.Contains("tp") || text.Contains("fp") ||
            text.Contains("fn") || text.Contains("tn"))
        {
            return "Number or metric value";
        }

        if (text.Contains("risk") || text.Contains("forbidden") || text.Contains("abuse"))
        {
            return "Concrete risk, forbidden behavior, or abuse case";
        }

        if (text.Contains("control") || text.Contains("validation") || text.Contains("approval"))
        {
            return "Guardrail, validation rule, approval, or test";
        }

        if (text.Contains("result") || text.Contains("decision"))
        {
            return "Pass/fail, ship/no-ship, or observed result";
        }

        if (!string.IsNullOrWhiteSpace(rowLabel) && rowLabel.StartsWith("Row ", StringComparison.OrdinalIgnoreCase))
        {
            return $"Enter {column.ToLowerInvariant()}";
        }

        return "";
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

    private static string EscapeTableCell(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return "";
        }

        return value
            .Replace("|", "\\|", StringComparison.Ordinal)
            .Replace("\r\n", "<br>", StringComparison.Ordinal)
            .Replace("\n", "<br>", StringComparison.Ordinal)
            .Trim();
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

    private static IReadOnlyList<WorksheetOption> DiagnosticScoreOptions()
    {
        return
        [
            new("0", "0 - I do not know this yet"),
            new("1", "1 - I recognize the term"),
            new("2", "2 - I can follow a guided example"),
            new("3", "3 - I can use it independently")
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

    [GeneratedRegex(@"^\|\s*(?<area>[^|]+?)\s*\|\s*[^|]*\|\s*[^|]*\|$", RegexOptions.Multiline)]
    private static partial Regex MarkdownTableRowRegex();

    [GeneratedRegex(@"^:?-{3,}:?$")]
    private static partial Regex TableSeparatorCellRegex();

    [GeneratedRegex(@"[^a-z0-9]+")]
    private static partial Regex SlugUnsafeRegex();

    [GeneratedRegex(@"-+")]
    private static partial Regex DuplicateDashRegex();
}
