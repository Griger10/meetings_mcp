using MeetingsMcp.Core;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MeetingsMcp.Host.Pages.Meetings;

public sealed class DetailsModel(IMeetingService service) : PageModel
{
    public Meeting? Meeting { get; private set; }

    public async Task OnGetAsync(int id, CancellationToken ct)
    {
        Meeting = await service.GetAsync(id, ct);
        if (Meeting is null)
        {
            Response.StatusCode = StatusCodes.Status404NotFound;
        }
    }
}
