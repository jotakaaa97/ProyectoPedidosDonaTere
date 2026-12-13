using PedidosDonaTere.Core.DTOs;

namespace PedidosDonaTere.Core.Validators;

public class PedidoCreateValidator
{
    public virtual ValidationResult IsValid(CreatePedidoDTO dto)
    {
        ValidationResult result = new();

        if (dto.ClienteId <= 0)
        {
            result.Errors.Add("Debe elegir un cliente");
        }

        // Regla del acta: nada para fecha pasada ni para el mismo día
        if (dto.FechaEntrega.Date <= DateTime.Today)
        {
            result.Errors.Add("La fecha de entrega debe ser a partir de mañana (no se aceptan pedidos para hoy ni fechas pasadas)");
        }

        if (dto.Detalles == null || dto.Detalles.Count == 0)
        {
            result.Errors.Add("El pedido debe incluir al menos un producto");
            return result;
        }

        if (dto.Detalles.Any(d => d.ProductoId <= 0))
        {
            result.Errors.Add("Hay un producto inválido en el pedido");
        }

        if (dto.Detalles.Any(d => d.Cantidad <= 0))
        {
            result.Errors.Add("Todas las cantidades deben ser mayores a 0");
        }

        if (dto.Detalles.GroupBy(d => d.ProductoId).Any(g => g.Count() > 1))
        {
            result.Errors.Add("Un producto no puede repetirse en el mismo pedido, sume las cantidades");
        }

        return result;
    }
}
