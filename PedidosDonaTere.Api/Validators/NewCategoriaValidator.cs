using PedidosDonaTere.Api.Entities;
using PedidosDonaTere.Api.Repositories;
using PedidosDonaTere.Core.DTOs;
using PedidosDonaTere.Core.Validators;

namespace PedidosDonaTere.Api.Validators
{
    public class NewCategoriaValidator : CategoriaCreateValidator
    {
        public NewCategoriaValidator(Repository<Categorias> repository)
        {
            Repository = repository;
        }

        public Repository<Categorias> Repository { get; }

        public override ValidationResult IsValid(CreateCategoriaDTO dto)
        {
            ValidationResult validation = base.IsValid(dto);
            if (!validation.IsValid) return validation;

            var nombreBuscado = dto.Nombre.Trim().ToLower();

            if (Repository.GetAll().Any(x => x.Nombre.ToLower() == nombreBuscado))
            {
                validation.Errors.Add("Ya existe una categoría con el mismo nombre");
            }

            return validation;
        }
    }
}
