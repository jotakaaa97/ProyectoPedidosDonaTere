using PedidosDonaTere.Api.Entities;
using PedidosDonaTere.Api.Repositories;
using PedidosDonaTere.Core;
using PedidosDonaTere.Core.DTOs;
using PedidosDonaTere.Core.Validators;
using PedidosDonaTere.Api.Common;
namespace PedidosDonaTere.Api.Validators
{
    public class EditPedidoEstadoValidator : CambiarEstadoValidator
    {
        public EditPedidoEstadoValidator(Repository<Pedidos> repository)
        {
            Repository = repository;
        }

        public Repository<Pedidos> Repository { get; }

        public override ValidationResult IsValid(CambiarEstadoDTO dto)
        {
            ValidationResult validation = base.IsValid(dto);
            if (!validation.IsValid) return validation;

            var pedido = Repository.GetById(dto.Id);
            if (pedido == null) return validation;  

            var nuevo = EstadoPedido.Todos.First(e =>
                e.Equals(dto.Estado.Trim(), StringComparison.OrdinalIgnoreCase));

            if (nuevo == EstadoPedido.Pendiente)
            {
                validation.Errors.Add("Un pedido no puede volver a Pendiente, use 'Entregado' o 'Cancelado'");
            }
            else if (pedido.Estado != EstadoPedido.Pendiente)
            {
                validation.Errors.Add($"El pedido ya está {pedido.Estado.ToLower()} y no puede cambiar de estado");
            }
            else if (nuevo == EstadoPedido.Cancelado && pedido.FechaEntrega.Date <= DateTime.Today)
            {
                // Regla del acta: el día de la entrega ya se compraron los ingredientes
                validation.Errors.Add("No se puede cancelar un pedido el día de la entrega ni después");
            }

            return validation;
        }
    }
}
