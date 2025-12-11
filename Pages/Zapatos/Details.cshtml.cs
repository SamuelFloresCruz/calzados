using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ZapatosApp.Data;
using ZapatosApp.Models;

namespace ZapatosApp.Pages.Zapatos;

public class DetailsModel : PageModel
{
    private readonly ZapatosContext _context;
    public DetailsModel(ZapatosContext context) => _context = context;

    public Zapato Zapato { get; set; } = default!;

    public async Task OnGetAsync(int id)
    {
        Zapato = await _context.Zapatos
            .Include(z => z.Categoria)
            .AsNoTracking()
            .FirstOrDefaultAsync(z => z.Id == id)
            ?? throw new Exception("Zapato no encontrado");
    }
}
