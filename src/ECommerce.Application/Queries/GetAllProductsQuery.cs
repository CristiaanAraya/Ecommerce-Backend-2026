using ECommerce.Application.DTOs;
using MediatR;

namespace ECommerce.Application.Queries;

public record GetAllProductsQuery : IRequest<IEnumerable<ProductDto>>;
