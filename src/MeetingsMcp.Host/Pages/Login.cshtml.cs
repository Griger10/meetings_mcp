using System.ComponentModel.DataAnnotations;
using MeetingsMcp.Host.Authentication;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MeetingsMcp.Host.Pages;

public sealed class LoginModel(TeamCredentials credentials) : PageModel
{
    [BindProperty, Required(ErrorMessage = "Введите ключ команды.")]
    public string Key { get; set; } = "";

    public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var team = credentials.Find(Key);
        if (team is null)
        {
            ModelState.AddModelError("", "Ключ не найден. Проверьте его и попробуйте ещё раз.");
            return Page();
        }

        await HttpContext.SignInAsync("Dashboard", credentials.CreatePrincipal(team, "Dashboard"));
        return Url.IsLocalUrl(returnUrl) ? LocalRedirect(returnUrl!) : RedirectToPage("/Index");
    }
}
