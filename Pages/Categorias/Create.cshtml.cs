using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ZapatosApp.Data;
using ZapatosApp.Models;

namespace ZapatosApp.Pages.Categorias;

public class CreateModel : PageModel
{
    private readonly ZapatosContext _context;
    public CreateModel(ZapatosContext context) => _context = context;

    [BindProperty]
    public Categoria Categoria { get; set; } = default!;

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();

        _context.Categorias.Add(Categoria);
        await _context.SaveChangesAsync();
        return RedirectToPage("Index");
    }
}
