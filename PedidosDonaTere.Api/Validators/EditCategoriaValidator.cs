using PedidosDonaTere.Api.Entities;
using PedidosDonaTere.Api.Repositories;
using PedidosDonaTere.Core.DTOs;
using PedidosDonaTere.Core.Validators;

namespace PedidosDonaTere.Api.Validators
{
    public class EditCategoriaValidator : CategoriaEditValidator
    {
        public EditCategoriaValidator(Repository<Categorias> repository)
        {
            Repository = repository;
        }

        public Repository<Categorias> Repository { get; }

        public override ValidationResult IsValid(EditCategoriaDTO dto)
        {
            ValidationResult validation = base.IsValid(dto);
            if (!validation.IsValid) return validation;

            if (Repository.GetAll().Any(x => x.Nombre.Equals(dto.Nombre.Trim(), StringComparison.OrdinalIgnoreCase) && x.Id != dto.Id))
            {
                validation.Errors.Add("Ya existe otra categoría con el mismo nombre");
            }

            return validation;
        }
    }
}
