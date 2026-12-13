using Microsoft.AspNetCore.Mvc;
using PedidosDonaTere.Api.Services;
using PedidosDonaTere.Api.Validators;
using PedidosDonaTere.Core.DTOs;

namespace PedidosDonaTere.Api.Controllers;

[ApiController]
[Route("api/pedidos")]
public class PedidosController : ControllerBase
{
    public PedidoService Service { get; }
    public NewPedidoValidator Validator { get; }
    public EditPedidoEstadoValidator EditValidator { get; }

    public PedidosController(PedidoService service, NewPedidoValidator validator,
        EditPedidoEstadoValidator editValidator)
    {
        Service = service;
        Validator = validator;
        EditValidator = editValidator;
    }

    [HttpGet]
    public IActionResult GetAll(DateTime? fechaEntrega, string? estado,
        bool? pagado, int? clienteId)
    {
        var data = Service.GetAll(fechaEntrega, estado, pagado, clienteId);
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
    public IActionResult Post(CreatePedidoDTO dto)
    {
        var result = Validator.IsValid(dto);

        if (result.IsValid)
        {
            var data = Service.Create(dto);
            return Ok(data);
        }
        return BadRequest(result.Errors);
    }

    // Marca el pedido como pagado o no pagado
    [HttpPut("{id:int}/pago")]
    public IActionResult PutPago(int id, CambiarPagoDTO dto)
    {
        dto.Id = id;
        var data = Service.CambiarPago(dto);
        if (data == null) return NotFound();

        return Ok(data);
    }

    // Cambia el estado del pedido a Entregado o Cancelado
    [HttpPut("{id:int}/estado")]
    public IActionResult PutEstado(int id, CambiarEstadoDTO dto)
    {
        dto.Id = id;
        var result = EditValidator.IsValid(dto);

        if (result.IsValid)
        {
            var data = Service.CambiarEstado(dto);
            if (data == null) return NotFound();

            return Ok(data);
        }
        return BadRequest(result.Errors);
    }
}
