using ZapatosApp.Models;

namespace ZapatosApp.Data;

public static class ZapatoContextSeed
{
    public static void Seed(ZapatosContext context)
    {
        if (!context.Categorias.Any())
        {
            context.Categorias.AddRange(
                new Categoria { Nombre = "Tenis" },
                new Categoria { Nombre = "Tacos" },
                new Categoria { Nombre = "Botas" },
                new Categoria { Nombre = "Botines" }
            );
            context.SaveChanges();
        }
    }
}
