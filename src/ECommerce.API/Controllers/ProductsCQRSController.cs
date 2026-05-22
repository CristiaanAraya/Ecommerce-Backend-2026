using ECommerce.Application.DTOs;
using ECommerce.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsCQRSController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProductsCQRSController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Obtiene todos los productos
    /// Query CQRS: GetAllProductsQuery
    /// </summary>
    [HttpGet("cqrs")]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<ProductDto>>> GetAllCQRS()
    {
        var query = new GetAllProductsQuery();
        var products = await _mediator.Send(query);
        return Ok(products);
    }

    /// <summary>
    /// Obtiene un producto por ID
    /// Query CQRS: GetProductQuery
    /// </summary>
    [HttpGet("cqrs/{id}")]
    [AllowAnonymous]
    public async Task<ActionResult<ProductDto>> GetByIdCQRS(int id)
    {
        var query = new GetProductQuery(id);
        var product = await _mediator.Send(query);
        return Ok(product);
    }

    /// <summary>
    /// Obtiene productos por categoría
    /// Query CQRS: GetProductsByCategoryQuery
    /// </summary>
    [HttpGet("cqrs/category/{categoryId}")]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<ProductDto>>> GetByCategoryCQRS(int categoryId)
    {
        var query = new GetProductsByCategoryQuery(categoryId);
        var products = await _mediator.Send(query);
        return Ok(products);
    }

    /// <summary>
    /// Crea un nuevo producto
    /// Command CQRS: CreateProductCommand
    /// Requiere rol: admin
    /// </summary>
    [HttpPost("cqrs")]
    [Authorize(Roles = "admin")]
    public async Task<ActionResult<ProductDto>> CreateCQRS(CreateProductDto dto)
    {
        var command = new CreateProductCommand(dto);
        var product = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetByIdCQRS), new { id = product.Id }, product);
    }

    /// <summary>
    /// Actualiza un producto existente
    /// Command CQRS: UpdateProductCommand
    /// Requiere rol: admin
    /// </summary>
    [HttpPut("cqrs/{id}")]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> UpdateCQRS(int id, CreateProductDto dto)
    {
        var command = new UpdateProductCommand(id, dto);
        await _mediator.Send(command);
        return NoContent();
    }

    /// <summary>
    /// Elimina un producto
    /// Command CQRS: DeleteProductCommand
    /// Requiere rol: admin
    /// </summary>
    [HttpDelete("cqrs/{id}")]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> DeleteCQRS(int id)
    {
        var command = new DeleteProductCommand(id);
        await _mediator.Send(command);
        return NoContent();
    }
}
