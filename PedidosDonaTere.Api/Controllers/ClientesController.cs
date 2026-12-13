using Microsoft.AspNetCore.Mvc;
using PedidosDonaTere.Api.Services;
using PedidosDonaTere.Api.Validators;
using PedidosDonaTere.Core.DTOs;

namespace PedidosDonaTere.Api.Controllers;

[ApiController]
[Route("api/clientes")]
public class ClientesController : ControllerBase
{
    public ClienteService Service { get; }
    public NewClienteValidator Validator { get; }
    public EditClienteValidator EditValidator { get; }

    public ClientesController(ClienteService service, NewClienteValidator validator,
        EditClienteValidator editValidator)
    {
        Service = service;
        Validator = validator;
        EditValidator = editValidator;
    }

    [HttpGet]
    public IActionResult GetAll(string? nombre)
    {
        var data = Service.GetAll(nombre);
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
    public IActionResult Post(CreateClienteDTO dto)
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
    public IActionResult Put(int id, EditClienteDTO dto)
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
        var result = Service.Delete(id);
        if (result == false) return NotFound();

        return Ok();
    }
}
