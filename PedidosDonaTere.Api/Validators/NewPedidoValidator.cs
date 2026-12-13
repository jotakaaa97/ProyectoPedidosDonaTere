using PedidosDonaTere.Api.Entities;
using PedidosDonaTere.Api.Repositories;
using PedidosDonaTere.Core.DTOs;
using PedidosDonaTere.Core.Validators;

namespace PedidosDonaTere.Api.Validators
{
    
    public class NewPedidoValidator : PedidoCreateValidator
    {
        public NewPedidoValidator(Repository<Clientes> repository, Repository<Productos> productosRepository)
        {
            Repository = repository;
            ProductosRepository = productosRepository;
        }

        public Repository<Clientes> Repository { get; }
        public Repository<Productos> ProductosRepository { get; }

        public override ValidationResult IsValid(CreatePedidoDTO dto)
        {
            ValidationResult validation = base.IsValid(dto);
            if (!validation.IsValid) return validation;

            if (!Repository.GetAll().Any(x => x.Id == dto.ClienteId && x.Activo))
            {
                validation.Errors.Add("El cliente indicado no existe");
            }

            var ids = dto.Detalles.Select(d => d.ProductoId).Distinct().ToList();
            var productos = ProductosRepository.Query().Where(p => ids.Contains(p.Id) && p.Activo).ToList();

            foreach (var detalle in dto.Detalles)
            {
                var producto = productos.FirstOrDefault(p => p.Id == detalle.ProductoId);

                if (producto == null)
                {
                    validation.Errors.Add($"El producto {detalle.ProductoId} no existe");
                }
                else if (!producto.Disponible)
                {
                    validation.Errors.Add($"'{producto.Nombre}' no está disponible");
                }
            }

            return validation;
        }
    }
}
