using CourseWeb.Models;
using CourseWeb.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CourseWeb.Pages;

public sealed class IndexModel(CourseRepository repository) : PageModel
{
    public IReadOnlyList<CourseModule> Modules { get; private set; } = [];

    public int ModuleCount => Modules.Count;

    public int CompletedCount => Modules.Count(module => module.ProgressPercent == 100);

    public int StartedCount => Modules.Count(module => module.ProgressPercent > 0);

    public int OverallProgress => ModuleCount == 0
        ? 0
        : (int)Math.Round(Modules.Sum(module => module.ProgressPercent) / (double)ModuleCount);

    public string CourseRoot => repository.CourseRoot;

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        Modules = await repository.GetModulesAsync(cancellationToken);
    }
}

