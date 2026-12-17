using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebLabsV06.Areas.Admin.Pages;

// Ограничение доступа с помощью роли (лабораторная работа №4)
[Authorize(Roles = "admin")]
public class IndexModel : PageModel
{
    public void OnGet()
    {
    }
}
