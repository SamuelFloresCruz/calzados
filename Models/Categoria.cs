using System.ComponentModel.DataAnnotations;

namespace ZapatosApp.Models;

public class Categoria
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Nombre { get; set; }

    public ICollection<Zapato>? Zapatos { get; set; }
}
