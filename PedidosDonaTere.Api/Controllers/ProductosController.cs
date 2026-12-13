using Microsoft.AspNetCore.Mvc;
using PedidosDonaTere.Api.Services;
using PedidosDonaTere.Api.Validators;
using PedidosDonaTere.Core.DTOs;

namespace PedidosDonaTere.Api.Controllers;

[ApiController]
[Route("api/productos")]
public class ProductosController : ControllerBase
{
    public ProductoService Service { get; }
    public NewProductoValidator Validator { get; }
    public EditProductoValidator EditValidator { get; }

    public ProductosController(ProductoService service, NewProductoValidator validator,
        EditProductoValidator editValidator)
    {
        Service = service;
        Validator = validator;
        EditValidator = editValidator;
    }

    [HttpGet]
    public IActionResult GetAll(int? categoriaId, bool? disponible)
    {
        var data = Service.GetAll(categoriaId, disponible);
        return Ok(data);
    }

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var data = Service.GetById(id);
        if (data == null) return NotFound();
        return Ok(data);
    }

    [HttpPost]
    public IActionResult Post(CreateProductoDTO dto)
    {
        var result = Validator.IsValid(dto);

        if (result.IsValid)
        {
            var data = Service.Create(dto);
            return Ok(data);
        }
        return BadRequest(result.Errors);
    }

    [HttpPut("{id:int}")]
    public IActionResult Put(int id, EditProductoDTO dto)
    {
        dto.Id = id;
        var result = EditValidator.IsValid(dto);

        if (result.IsValid)
        {
            var data = Service.Update(dto);
            if (data == null) return NotFound();

            return Ok(data);
        }
        return BadRequest(result.Errors);
    }

    // Activa o desactiva el producto del dia sin eliminarlo
    [HttpPut("{id:int}/disponibilidad")]
    public IActionResult PutDisponibilidad(int id, CambiarDisponibilidadDTO dto)
    {
        dto.Id = id;
        var data = Service.CambiarDisponibilidad(dto);
        if (data == null) return NotFound();

        return Ok(data);
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var result = Service.Delete(id);
        if (result == false) return NotFound();

        return Ok();
    }
}
