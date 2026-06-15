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
                : ParseWorksheetSections(await File.ReadAllTextAsync(workTemplatePath, cancellationToken));
            var answerPath = GetAnswerPath(number);
            var answers = await ReadAnswerFileAsync(number, answerPath, cancellationToken);
            var answeredCount = sections.Count(section =>
                answers.Answers.TryGetValue(section.Key, out var value) &&
                !string.IsNullOrWhiteSpace(value));

            modules.Add(new CourseModule(
                id,
                number,
                title,
                path,
                workTemplatePath,
                answerPath,
                sections.Count,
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
            : ParseWorksheetSections(await File.ReadAllTextAsync(module.WorkTemplatePath, cancellationToken));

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

    private IReadOnlyList<WorksheetSection> ParseWorksheetSections(string markdown)
    {
        var matches = H2Regex().Matches(markdown);
        if (matches.Count == 0)
        {
            return [];
        }

        var sections = new List<WorksheetSection>(matches.Count);

        for (var i = 0; i < matches.Count; i++)
        {
            var current = matches[i];
            var nextStart = i + 1 < matches.Count ? matches[i + 1].Index : markdown.Length;
            var title = current.Groups["title"].Value.Trim();
            var contentStart = current.Index + current.Length;
            var promptMarkdown = markdown[contentStart..nextStart].Trim();

            sections.Add(new WorksheetSection(
                Slug(title),
                title,
                promptMarkdown,
                Markdown.ToHtml(promptMarkdown, _markdownPipeline)));
        }

        return sections;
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

    [GeneratedRegex(@"[^a-z0-9]+")]
    private static partial Regex SlugUnsafeRegex();

    [GeneratedRegex(@"-+")]
    private static partial Regex DuplicateDashRegex();
}

