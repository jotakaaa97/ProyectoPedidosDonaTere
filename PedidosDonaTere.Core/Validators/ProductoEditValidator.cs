using PedidosDonaTere.Core.DTOs;

namespace PedidosDonaTere.Core.Validators;

public class ProductoEditValidator
{
    public virtual ValidationResult IsValid(EditProductoDTO dto)
    {
        ValidationResult result = new();
        if (dto.Id <= 0)
        {
            result.Errors.Add("El id del producto es inválido");
        }
        if (string.IsNullOrWhiteSpace(dto.Nombre))
        {
            result.Errors.Add("El nombre del producto está vacío");
        }
        else if (dto.Nombre.Trim().Length > 100)
        {
            result.Errors.Add("El nombre del producto no puede exceder 100 caracteres");
        }
        if (dto.Precio <= 0)
        {
            result.Errors.Add("El precio debe ser mayor a 0");
        }
        if (dto.CategoriaId <= 0)
        {
            result.Errors.Add("Debe elegir una categoría");
        }
        return result;
    }
}
