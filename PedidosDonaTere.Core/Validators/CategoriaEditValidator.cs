using PedidosDonaTere.Core.DTOs;

namespace PedidosDonaTere.Core.Validators;

public class CategoriaEditValidator
{
    public virtual ValidationResult IsValid(EditCategoriaDTO dto)
    {
        ValidationResult result = new();
        if (dto.Id <= 0)
        {
            result.Errors.Add("El id de la categoría es inválido");
        }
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
