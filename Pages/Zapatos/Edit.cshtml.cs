using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ZapatosApp.Data;
using ZapatosApp.Models;

namespace ZapatosApp.Pages.Zapatos;

public class EditModel : PageModel
{
    private readonly ZapatosContext _context;
    public EditModel(ZapatosContext context) => _context = context;

    [BindProperty]
    public Zapato Zapato { get; set; } = default!;

    public SelectList CategoriasSelect { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        Zapato = await _context.Zapatos.FindAsync(id) ?? throw new Exception("Zapato no encontrado");
        var categorias = await _context.Categorias.AsNoTracking().ToListAsync();
        CategoriasSelect = new SelectList(categorias, "Id", "Nombre", Zapato.CategoriaId);
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            var categorias = await _context.Categorias.AsNoTracking().ToListAsync();
            CategoriasSelect = new SelectList(categorias, "Id", "Nombre", Zapato.CategoriaId);
            return Page();
        }

        _context.Attach(Zapato).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return RedirectToPage("Index");
    }
}
