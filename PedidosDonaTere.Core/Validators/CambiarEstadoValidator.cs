using PedidosDonaTere.Core.DTOs;

namespace PedidosDonaTere.Core.Validators;

public class CambiarEstadoValidator
{
    private static readonly string[] EstadosPermitidos =
    [
        "Pendiente",
        "Entregado",
        "Cancelado"
    ];

    public virtual ValidationResult IsValid(CambiarEstadoDTO dto)
    {
        ValidationResult result = new();

        if (dto.Id <= 0)
        {
            result.Errors.Add("El id del pedido es inválido");
        }

        var valido = !string.IsNullOrWhiteSpace(dto.Estado) &&
                     EstadosPermitidos.Any(e =>
                         e.Equals(dto.Estado.Trim(), StringComparison.OrdinalIgnoreCase));

        if (!valido)
        {
            result.Errors.Add($"Estado inválido. Valores permitidos: {string.Join(", ", EstadosPermitidos)}");
        }

        return result;
    }
}