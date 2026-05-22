namespace ECommerce.API.Controllers;

using ECommerce.Domain.ValueObjects;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class ValueObjectsTestController : ControllerBase
{
    /// <summary>
    /// Prueba de Money - Operaciones con dinero
    /// </summary>
    [HttpPost("money/create")]
    [AllowAnonymous]
    public ActionResult<object> CreateMoney([FromBody] MoneyTestRequest request)
    {
        try
        {
            var money = new Money(request.Amount, request.Currency ?? "USD");
            return Ok(new
            {
                success = true,
                data = new
                {
                    amount = money.Amount,
                    currency = money.Currency,
                    formatted = money.ToString()
                }
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { success = false, error = ex.Message });
        }
    }

    /// <summary>
    /// Prueba de Money - Suma de dos monedas
    /// </summary>
    [HttpPost("money/add")]
    [AllowAnonymous]
    public ActionResult<object> AddMoney([FromBody] MoneyOperationRequest request)
    {
        try
        {
            var money1 = new Money(request.Amount1, request.Currency1 ?? "USD");
            var money2 = new Money(request.Amount2, request.Currency2 ?? "USD");
            var result = money1.Add(money2);
            return Ok(new
            {
                success = true,
                data = new
                {
                    operand1 = money1.ToString(),
                    operand2 = money2.ToString(),
                    result = result.ToString()
                }
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { success = false, error = ex.Message });
        }
    }

    /// <summary>
    /// Prueba de Email - Validación de email
    /// </summary>
    [HttpPost("email/validate")]
    [AllowAnonymous]
    public ActionResult<object> ValidateEmail([FromBody] EmailTestRequest request)
    {
        try
        {
            var email = new Email(request.Email);
            return Ok(new
            {
                success = true,
                data = new
                {
                    email = email.Value,
                    isValid = true
                }
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { success = false, error = ex.Message });
        }
    }

    /// <summary>
    /// Prueba de SKU - Validación de SKU de producto
    /// </summary>
    [HttpPost("sku/validate")]
    [AllowAnonymous]
    public ActionResult<object> ValidateSku([FromBody] SkuTestRequest request)
    {
        try
        {
            var sku = new Sku(request.Sku);
            return Ok(new
            {
                success = true,
                data = new
                {
                    sku = sku.Value,
                    isValid = true
                }
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { success = false, error = ex.Message });
        }
    }

    /// <summary>
    /// Prueba de PersonName - Creación de nombre completo
    /// </summary>
    [HttpPost("person-name/create")]
    [AllowAnonymous]
    public ActionResult<object> CreatePersonName([FromBody] PersonNameTestRequest request)
    {
        try
        {
            var name = new PersonName(request.FirstName, request.LastName);
            return Ok(new
            {
                success = true,
                data = new
                {
                    firstName = name.FirstName,
                    lastName = name.LastName,
                    fullName = name.FullName
                }
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { success = false, error = ex.Message });
        }
    }

    /// <summary>
    /// Prueba de Quantity - Validación de cantidad
    /// </summary>
    [HttpPost("quantity/create")]
    [AllowAnonymous]
    public ActionResult<object> CreateQuantity([FromBody] QuantityTestRequest request)
    {
        try
        {
            var quantity = new Quantity(request.Value);
            return Ok(new
            {
                success = true,
                data = new
                {
                    value = quantity.Value,
                    formatted = quantity.ToString()
                }
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { success = false, error = ex.Message });
        }
    }

    /// <summary>
    /// Prueba de ProductDescription - Validación de descripción
    /// </summary>
    [HttpPost("product-description/validate")]
    [AllowAnonymous]
    public ActionResult<object> ValidateProductDescription([FromBody] ProductDescriptionTestRequest request)
    {
        try
        {
            var description = new ProductDescription(request.Description);
            return Ok(new
            {
                success = true,
                data = new
                {
                    description = description.Value,
                    length = description.Value.Length
                }
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { success = false, error = ex.Message });
        }
    }

    /// <summary>
    /// Prueba de CategoryName - Validación de nombre de categoría
    /// </summary>
    [HttpPost("category-name/validate")]
    [AllowAnonymous]
    public ActionResult<object> ValidateCategoryName([FromBody] CategoryNameTestRequest request)
    {
        try
        {
            var categoryName = new CategoryName(request.Name);
            return Ok(new
            {
                success = true,
                data = new
                {
                    name = categoryName.Value
                }
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { success = false, error = ex.Message });
        }
    }

    /// <summary>
    /// GET - Devuelve ejemplos de datos válidos para todos los Value Objects
    /// </summary>
    [HttpGet("examples")]
    [AllowAnonymous]
    public ActionResult<object> GetExamples()
    {
        return Ok(new
        {
            money = new { amount = 99.99, currency = "USD" },
            email = new { email = "user@example.com" },
            sku = new { sku = "PROD-001" },
            personName = new { firstName = "Juan", lastName = "Pérez" },
            quantity = new { value = 10 },
            productDescription = new { description = "Este es un producto de excelente calidad con características innovadoras" },
            categoryName = new { name = "Electrónica" }
        });
    }
}

// DTOs para las pruebas
public class MoneyTestRequest
{
    public decimal Amount { get; set; }
    public string? Currency { get; set; }
}

public class MoneyOperationRequest
{
    public decimal Amount1 { get; set; }
    public string? Currency1 { get; set; }
    public decimal Amount2 { get; set; }
    public string? Currency2 { get; set; }
}

public class EmailTestRequest
{
    public string Email { get; set; } = null!;
}

public class SkuTestRequest
{
    public string Sku { get; set; } = null!;
}

public class PersonNameTestRequest
{
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
}

public class QuantityTestRequest
{
    public int Value { get; set; }
}

public class ProductDescriptionTestRequest
{
    public string Description { get; set; } = null!;
}

public class CategoryNameTestRequest
{
    public string Name { get; set; } = null!;
}
