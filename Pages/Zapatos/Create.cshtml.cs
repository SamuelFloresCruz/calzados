using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ZapatosApp.Data;
using ZapatosApp.Models;
using Microsoft.EntityFrameworkCore;

namespace ZapatosApp.Pages.Zapatos;

public class CreateModel : PageModel
{
    private readonly ZapatosContext _context;
    public CreateModel(ZapatosContext context) => _context = context;

    [BindProperty]
    public Zapato Zapato { get; set; } = default!;

    public SelectList CategoriasSelect { get; set; } = default!;

    public async Task OnGetAsync()
    {
        var categorias = await _context.Categorias.AsNoTracking().ToListAsync();
        CategoriasSelect = new SelectList(categorias, "Id", "Nombre");
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            var categorias = await _context.Categorias.AsNoTracking().ToListAsync();
            CategoriasSelect = new SelectList(categorias, "Id", "Nombre");
            return Page();
        }

        _context.Zapatos.Add(Zapato);
        await _context.SaveChangesAsync();
        return RedirectToPage("Index");
    }
}
