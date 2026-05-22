using FluentValidation;
using ECommerce.Application.DTOs;

namespace ECommerce.Application.Validators;

public class CreateOrderValidator : AbstractValidator<CreateOrderDto>
{
    public CreateOrderValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty()
            .WithMessage("El ID de usuario es requerido");

        RuleFor(x => x.Items)
            .NotEmpty()
            .WithMessage("La orden debe tener al menos un producto");

        RuleForEach(x => x.Items).ChildRules(items =>
        {
            items.RuleFor(item => item.ProductId)
                .NotEmpty()
                .WithMessage("El ID del producto es requerido");

            items.RuleFor(item => item.Quantity)
                .InclusiveBetween(1, 100)
                .WithMessage("La cantidad debe estar entre 1 y 100");
        });
    }
}
