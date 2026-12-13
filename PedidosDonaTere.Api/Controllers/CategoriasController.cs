using Microsoft.AspNetCore.Mvc;
using PedidosDonaTere.Api.Services;
using PedidosDonaTere.Api.Validators;
using PedidosDonaTere.Core.DTOs;

namespace PedidosDonaTere.Api.Controllers;

[ApiController]
[Route("api/categorias")]
public class CategoriasController : ControllerBase
{
    public CategoriaService Service { get; }
    public NewCategoriaValidator Validator { get; }
    public EditCategoriaValidator EditValidator { get; }
    public DeleteCategoriaValidator DeleteValidator { get; }

    public CategoriasController(CategoriaService service, NewCategoriaValidator validator,
        EditCategoriaValidator editValidator, DeleteCategoriaValidator deleteValidator)
    {
        Service = service;
        Validator = validator;
        EditValidator = editValidator;
        DeleteValidator = deleteValidator;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        var data = Service.GetAll();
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
    public IActionResult Post(CreateCategoriaDTO dto)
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
    public IActionResult Put(int id, EditCategoriaDTO dto)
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

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var validation = DeleteValidator.IsValid(id);
        if (!validation.IsValid) return BadRequest(validation.Errors);

        var result = Service.Delete(id);
        if (result == false) return NotFound();

        return Ok();
    }
}
