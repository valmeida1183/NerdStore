using System.ComponentModel.DataAnnotations;

namespace NerdStore.Catalogo.Application.DTOs;

public class CategoriaDTO
{
    [Key]
    public Guid Id { get; set; }

    [Required(ErrorMessage = "O campo {0} é obrigatório")]
    public required string Nome { get; set; }

    [Required(ErrorMessage = "O campo {0} é obrigatório")]
    public int Codigo { get; set; }
}
