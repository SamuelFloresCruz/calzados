using Microsoft.AspNetCore.Mvc.RazorPages;
using ZapatosApp.Data;
using ZapatosApp.Models;

namespace ZapatosApp.Pages.Categorias;

public class DetailsModel : PageModel
{
    private readonly ZapatosContext _context;
    public DetailsModel(ZapatosContext context) => _context = context;

    public Categoria Categoria { get; set; } = default!;

    public async Task OnGetAsync(int id)
    {
        Categoria = await _context.Categorias.FindAsync(id) ?? throw new Exception("Categoría no encontrada");
    }
}
