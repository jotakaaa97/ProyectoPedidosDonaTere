using PedidosDonaTere.Api.Entities;
using PedidosDonaTere.Api.Repositories;
using PedidosDonaTere.Core.DTOs;
using PedidosDonaTere.Core.Validators;

namespace PedidosDonaTere.Api.Validators
{
    public class NewClienteValidator : ClienteCreateValidator
    {
        public NewClienteValidator(Repository<Clientes> repository)
        {
            Repository = repository;
        }

        public Repository<Clientes> Repository { get; }

        public override ValidationResult IsValid(CreateClienteDTO dto)
        {
            ValidationResult validation = base.IsValid(dto);
            if (!validation.IsValid) return validation;

            if (Repository.GetAll().Any(x => x.Telefono == dto.Telefono.Trim()))
            {
                validation.Errors.Add("Ya existe un cliente con el mismo teléfono");
            }

            return validation;
        }
    }
}
