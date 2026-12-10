using MeetingsMcp.Core;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MeetingsMcp.Host.Pages;

public sealed class IndexModel(IMeetingService service) : PageModel
{
    public const int PageSize = 20;

    [BindProperty(SupportsGet = true)] public string? Query { get; set; }
    [BindProperty(SupportsGet = true)] public DateOnly? From { get; set; }
    [BindProperty(SupportsGet = true)] public DateOnly? To { get; set; }
    [BindProperty(SupportsGet = true)] public int PageNumber { get; set; } = 1;

    public IReadOnlyList<MeetingListItem> Meetings { get; private set; } = [];
    public bool HasNext { get; private set; }
    public bool HasFilters => !string.IsNullOrWhiteSpace(Query) || From.HasValue || To.HasValue;

    public async Task OnGetAsync(CancellationToken ct)
    {
        if (PageNumber < 1 || PageNumber > int.MaxValue / PageSize)
        {
            PageNumber = 1;
        }

        if (!ModelState.IsValid)
        {
            ModelState.AddModelError("", "Проверьте даты и номер страницы.");
            return;
        }

        try
        {
            var results = await service.SearchAsync(Query, From, To, (PageNumber - 1) * PageSize, PageSize + 1, ct);
            HasNext = results.Count > PageSize;
            Meetings = results.Take(PageSize).ToArray();
        }
        catch (MeetingValidationException)
        {
            ModelState.AddModelError("", "Проверьте диапазон дат. Поисковый запрос — не более 300 символов.");
        }
    }
}
