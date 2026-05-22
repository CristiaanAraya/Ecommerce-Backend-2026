using ECommerce.Application.DTOs;
using MediatR;

namespace ECommerce.Application.Queries;

public record CreateProductCommand(CreateProductDto Dto) : IRequest<ProductDto>;
