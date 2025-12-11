using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ZapatosApp.Data;
using ZapatosApp.Models;

namespace ZapatosApp.Pages.Zapatos;

public class DeleteModel : PageModel
{
    private readonly ZapatosContext _context;
    public DeleteModel(ZapatosContext context) => _context = context;

    [BindProperty]
    public Zapato Zapato { get; set; } = default!;

    public async Task OnGetAsync(int id)
    {
        Zapato = await _context.Zapatos.FindAsync(id) ?? throw new Exception("Zapato no encontrado");
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var toDelete = await _context.Zapatos.FindAsync(Zapato.Id);
        if (toDelete != null)
        {
            _context.Zapatos.Remove(toDelete);
            await _context.SaveChangesAsync();
        }
        return RedirectToPage("Index");
    }
}
