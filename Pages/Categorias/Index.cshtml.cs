using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ZapatosApp.Data;
using ZapatosApp.Models;

namespace ZapatosApp.Pages.Categorias;

public class IndexModel : PageModel
{
    private readonly ZapatosContext _context;
    public IndexModel(ZapatosContext context) => _context = context;

    public IList<Categoria> Categorias { get; set; } = default!;

    public async Task OnGetAsync()
    {
        Categorias = await _context.Categorias.AsNoTracking().ToListAsync();
    }
}
