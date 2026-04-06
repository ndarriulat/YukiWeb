using Microsoft.AspNetCore.Mvc.RazorPages;
using YukiWeb.Models;

namespace YukiWeb.Pages;

public class IndexModel(SiteContent content) : PageModel
{
    public SiteContent Site { get; } = content;

    public void OnGet() { }
}
