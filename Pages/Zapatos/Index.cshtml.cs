using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ZapatosApp.Data;
using ZapatosApp.Models;

namespace ZapatosApp.Pages.Zapatos;

public class IndexModel : PageModel
{
    private readonly ZapatosContext _context;
    public IndexModel(ZapatosContext context) => _context = context;

    public IList<Zapato> Zapatos { get; set; } = default!;

    public async Task OnGetAsync()
    {
        Zapatos = await _context.Zapatos
            .Include(z => z.Categoria)
            .AsNoTracking()
            .ToListAsync();
    }
}
