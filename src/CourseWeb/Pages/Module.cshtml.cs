using CourseWeb.Models;
using CourseWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CourseWeb.Pages;

public sealed class ModuleModel(CourseRepository repository) : PageModel
{
    public ModuleWorkspace? Workspace { get; private set; }

    public IReadOnlyList<CourseModule> Modules { get; private set; } = [];

    public CourseModule? PreviousModule { get; private set; }

    public CourseModule? NextModule { get; private set; }

    [TempData]
    public string? Notice { get; set; }

    public async Task<IActionResult> OnGetAsync(string id = "00", CancellationToken cancellationToken = default)
    {
        await LoadAsync(id, cancellationToken);
        return Workspace is null ? NotFound() : Page();
    }

    public async Task<IActionResult> OnPostSaveAsync(string id, CancellationToken cancellationToken)
    {
        var answers = ExtractAnswers();
        await repository.SaveAnswersAsync(id, answers, cancellationToken);
        Notice = "Saved";
        return RedirectToPage("/Module", new { id });
    }

    public async Task<IActionResult> OnGetDownloadAsync(string id = "00", CancellationToken cancellationToken = default)
    {
        await LoadAsync(id, cancellationToken);
        if (Workspace is null)
        {
            return NotFound();
        }

        var markdown = repository.RenderAnswersMarkdown(Workspace);
        var fileName = $"module-{Workspace.Module.Number}-answers.md";
        return File(System.Text.Encoding.UTF8.GetBytes(markdown), "text/markdown", fileName);
    }

    private async Task LoadAsync(string id, CancellationToken cancellationToken)
    {
        Modules = await repository.GetModulesAsync(cancellationToken);
        Workspace = await repository.GetWorkspaceAsync(id, cancellationToken);

        if (Workspace is null)
        {
            return;
        }

        var index = Modules.ToList().FindIndex(module => module.Number == Workspace.Module.Number);
        if (index > 0)
        {
            PreviousModule = Modules[index - 1];
        }

        if (index >= 0 && index < Modules.Count - 1)
        {
            NextModule = Modules[index + 1];
        }
    }

    private Dictionary<string, string> ExtractAnswers()
    {
        const string prefix = "answers:";
        return Request.Form
            .Where(pair => pair.Key.StartsWith(prefix, StringComparison.Ordinal))
            .ToDictionary(
                pair => pair.Key[prefix.Length..],
                pair => pair.Value.Count == 0 ? "" : pair.Value[^1] ?? "",
                StringComparer.OrdinalIgnoreCase);
    }
}
