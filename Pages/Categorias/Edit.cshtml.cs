using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ZapatosApp.Data;
using ZapatosApp.Models;

namespace ZapatosApp.Pages.Categorias;

public class EditModel : PageModel
{
    private readonly ZapatosContext _context;
    public EditModel(ZapatosContext context) => _context = context;

    [BindProperty]
    public Categoria Categoria { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        Categoria = await _context.Categorias.FindAsync(id) ?? throw new Exception("Categoría no encontrada");
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();

        _context.Attach(Categoria).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return RedirectToPage("Index");
    }
}
