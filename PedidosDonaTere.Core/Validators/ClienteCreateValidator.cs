using System.Text.RegularExpressions;
using PedidosDonaTere.Core.DTOs;

namespace PedidosDonaTere.Core.Validators;

public class ClienteCreateValidator
{
    public virtual ValidationResult IsValid(CreateClienteDTO dto)
    {
        ValidationResult result = new();
        if (string.IsNullOrWhiteSpace(dto.Nombre))
        {
            result.Errors.Add("El nombre del cliente está vacío");
        }
        else if (dto.Nombre.Trim().Length > 100)
        {
            result.Errors.Add("El nombre del cliente no puede exceder 100 caracteres");
        }
        if (string.IsNullOrWhiteSpace(dto.Telefono))
        {
            result.Errors.Add("El teléfono está vacío");
        }
        else if (!Regex.IsMatch(dto.Telefono.Trim(), @"^[0-9+\-\s()]{7,20}$"))
        {
            result.Errors.Add("El teléfono solo puede tener números, +, -, paréntesis y espacios (7 a 20 caracteres)");
        }
        return result;
    }
}
