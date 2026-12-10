using System.ComponentModel.DataAnnotations;
using MeetingsMcp.Core;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MeetingsMcp.Host.Pages.Meetings;

public sealed class CreateModel(IMeetingService service) : PageModel
{
    [BindProperty] public MeetingInput Input { get; set; } = new();

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync(CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        try
        {
            var id = await service.CreateAsync(new CreateMeetingRequest(
                Input.Subject, Input.Date!.Value, Input.Transcript, Input.Summary), ct);
            TempData["Created"] = true;
            return RedirectToPage("/Meetings/Details", new { id });
        }
        catch (MeetingValidationException)
        {
            ModelState.AddModelError("", "Проверьте обязательные поля и длину текста.");
            return Page();
        }
    }

    public sealed class MeetingInput
    {
        [Required(ErrorMessage = "Укажите тему встречи.")]
        [StringLength(300, ErrorMessage = "Тема — не более 300 символов.")]
        public string Subject { get; set; } = "";

        [Required(ErrorMessage = "Укажите дату встречи.")]
        public DateOnly? Date { get; set; } = DateOnly.FromDateTime(DateTime.Today);

        [Required(ErrorMessage = "Добавьте полную транскрипцию.")]
        [StringLength(1_000_000, ErrorMessage = "Транскрипция — не более 1 000 000 символов.")]
        public string Transcript { get; set; } = "";

        [Required(ErrorMessage = "Добавьте резюме встречи.")]
        [StringLength(100_000, ErrorMessage = "Резюме — не более 100 000 символов.")]
        public string Summary { get; set; } = "";
    }
}
