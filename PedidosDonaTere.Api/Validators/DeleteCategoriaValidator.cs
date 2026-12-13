using PedidosDonaTere.Api.Entities;
using PedidosDonaTere.Api.Repositories;
using PedidosDonaTere.Core.Validators;

namespace PedidosDonaTere.Api.Validators
{
    public class DeleteCategoriaValidator : CategoriaDeleteValidator
    {
        public DeleteCategoriaValidator(Repository<Productos> repository)
        {
            Repository = repository;
        }

        public Repository<Productos> Repository { get; }

        public override ValidationResult IsValid(int id)
        {
            ValidationResult validation = base.IsValid(id);
            if (!validation.IsValid) return validation;

            if (Repository.GetAll().Any(x => x.CategoriaId == id && x.Activo))
            {
                validation.Errors.Add("No se puede eliminar una categoría que todavía tiene productos activos");
            }

            return validation;
        }
    }
}
