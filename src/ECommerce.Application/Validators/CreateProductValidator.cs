using FluentValidation;
using ECommerce.Application.DTOs;

namespace ECommerce.Application.Validators;

public class CreateProductValidator : AbstractValidator<CreateProductDto>
{
    public CreateProductValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre del producto es requerido")
            .MinimumLength(3).WithMessage("El nombre debe tener al menos 3 caracteres")
            .MaximumLength(200).WithMessage("El nombre no puede exceder 200 caracteres");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("La descripción es requerida")
            .MinimumLength(10).WithMessage("La descripción debe tener al menos 10 caracteres")
            .MaximumLength(1000).WithMessage("La descripción no puede exceder 1000 caracteres");

        RuleFor(x => x.Price)
            .NotEmpty().WithMessage("El precio es requerido")
            .GreaterThan(0m).WithMessage("El precio debe ser mayor a 0")
            .LessThanOrEqualTo(999999.99m).WithMessage("El precio no puede exceder 999999.99");

        RuleFor(x => x.Stock)
            .NotEmpty().WithMessage("El inventario es requerido")
            .GreaterThanOrEqualTo(0).WithMessage("El inventario no puede ser negativo")
            .LessThanOrEqualTo(999999).WithMessage("El inventario no puede exceder 999999");

        RuleFor(x => x.Sku)
            .NotEmpty().WithMessage("El SKU es requerido")
            .Matches(@"^[A-Z0-9-]+$").WithMessage("El SKU debe contener solo letras mayúsculas, números y guiones")
            .MaximumLength(50).WithMessage("El SKU no puede exceder 50 caracteres");

        RuleFor(x => x.CategoryId)
            .NotEmpty().WithMessage("La categoría es requerida")
            .GreaterThan(0).WithMessage("La categoría debe ser válida");
    }
}
