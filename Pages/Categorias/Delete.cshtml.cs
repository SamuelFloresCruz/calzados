using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ZapatosApp.Data;
using ZapatosApp.Models;

namespace ZapatosApp.Pages.Categorias;

public class DeleteModel : PageModel
{
    private readonly ZapatosContext _context;
    public DeleteModel(ZapatosContext context) => _context = context;

    [BindProperty]
    public Categoria Categoria { get; set; } = default!;

    public async Task OnGetAsync(int id)
    {
        Categoria = await _context.Categorias.FindAsync(id) ?? throw new Exception("Categoría no encontrada");
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var toDelete = await _context.Categorias.FindAsync(Categoria.Id);
        if (toDelete != null)
        {
            // opcional: comprobar relaciones con Zapatos antes de eliminar
            _context.Categorias.Remove(toDelete);
            await _context.SaveChangesAsync();
        }
        return RedirectToPage("Index");
    }
}
