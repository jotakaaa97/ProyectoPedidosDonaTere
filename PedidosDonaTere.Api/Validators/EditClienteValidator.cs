using PedidosDonaTere.Api.Entities;
using PedidosDonaTere.Api.Repositories;
using PedidosDonaTere.Core.DTOs;
using PedidosDonaTere.Core.Validators;

namespace PedidosDonaTere.Api.Validators
{
    public class EditClienteValidator : ClienteEditValidator
    {
        public EditClienteValidator(Repository<Clientes> repository)
        {
            Repository = repository;
        }

        public Repository<Clientes> Repository { get; }

        public override ValidationResult IsValid(EditClienteDTO dto)
        {
            ValidationResult validation = base.IsValid(dto);
            if (!validation.IsValid) return validation;

            if (Repository.GetAll().Any(x => x.Telefono == dto.Telefono.Trim() && x.Id != dto.Id))
            {
                validation.Errors.Add("Ya existe otro cliente con el mismo teléfono");
            }

            return validation;
        }
    }
}
