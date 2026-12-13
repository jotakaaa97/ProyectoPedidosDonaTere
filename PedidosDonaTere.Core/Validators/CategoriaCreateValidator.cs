using PedidosDonaTere.Core.DTOs;

namespace PedidosDonaTere.Core.Validators;

public class CategoriaCreateValidator
{
    public virtual ValidationResult IsValid(CreateCategoriaDTO dto)
    {
        ValidationResult result = new();
        if (string.IsNullOrWhiteSpace(dto.Nombre))
        {
            result.Errors.Add("El nombre de la categoría está vacío");
        }
        else if (dto.Nombre.Trim().Length > 50)
        {
            result.Errors.Add("El nombre de la categoría no puede exceder 50 caracteres");
        }
        return result;
    }
}
