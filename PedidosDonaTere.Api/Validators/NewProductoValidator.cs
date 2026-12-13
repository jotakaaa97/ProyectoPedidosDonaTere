using PedidosDonaTere.Api.Entities;
using PedidosDonaTere.Api.Repositories;
using PedidosDonaTere.Core.DTOs;
using PedidosDonaTere.Core.Validators;

namespace PedidosDonaTere.Api.Validators
{
    public class NewProductoValidator : ProductoCreateValidator
    {
        public NewProductoValidator(Repository<Productos> repository, Repository<Categorias> categoriasRepository)
        {
            Repository = repository;
            CategoriasRepository = categoriasRepository;
        }

        public Repository<Productos> Repository { get; }
        public Repository<Categorias> CategoriasRepository { get; }

        public override ValidationResult IsValid(CreateProductoDTO dto)
        {
            ValidationResult validation = base.IsValid(dto);
            if (!validation.IsValid) return validation;

            if (!CategoriasRepository.GetAll().Any(x => x.Id == dto.CategoriaId && x.Activo))
            {
                validation.Errors.Add("La categoría indicada no existe");
            }

            var nombreBuscado = dto.Nombre.Trim().ToLower();

            if (Repository.GetAll().Any(x => x.Nombre.ToLower() == nombreBuscado))
            {
                validation.Errors.Add("Ya existe un producto con el mismo nombre");
            }

            return validation;
        }
    }
}
