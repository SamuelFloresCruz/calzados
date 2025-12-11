using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ZapatosApp.Models;

public class Zapato
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Marca { get; set; }

    [Required]
    [StringLength(100)]
    public string Modelo { get; set; }

    [Range(0, 100000)]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Precio { get; set; }

    [Range(15, 60)]
    public int Talla { get; set; }

    // FK
    public int CategoriaId { get; set; }
    public Categoria? Categoria { get; set; }
}
