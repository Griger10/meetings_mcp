using MeetingsMcp.Core;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MeetingsMcp.Host.Pages.Meetings;

public sealed class EditModel(IMeetingService service) : PageModel
{
    [BindProperty] public CreateModel.MeetingInput Input { get; set; } = new();

    public int MeetingId { get; private set; }

    public async Task<IActionResult> OnGetAsync(int id, CancellationToken ct)
    {
        var meeting = await service.GetAsync(id, ct);
        if (meeting is null)
        {
            return NotFound();
        }

        MeetingId = id;
        Input = new CreateModel.MeetingInput
        {
            Subject = meeting.Subject,
            Date = meeting.Date,
            Transcript = meeting.Transcript,
            Summary = meeting.Summary
        };
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id, CancellationToken ct)
    {
        if (await service.GetAsync(id, ct) is null)
        {
            return NotFound();
        }

        MeetingId = id;
        if (!ModelState.IsValid)
        {
            return Page();
        }

        try
        {
            var result = await service.EditAsync(id, new EditMeetingRequest(
                Input.Subject, Input.Date!.Value, Input.Transcript, Input.Summary), ct);
            if (result == -1)
            {
                return NotFound();
            }

            TempData["Updated"] = true;
            return RedirectToPage("/Meetings/Details", new { id });
        }
        catch (MeetingValidationException)
        {
            ModelState.AddModelError("", "Проверьте обязательные поля и длину текста.");
            return Page();
        }
    }
}
