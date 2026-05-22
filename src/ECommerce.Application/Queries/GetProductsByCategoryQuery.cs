using ECommerce.Application.DTOs;
using MediatR;

namespace ECommerce.Application.Queries;

public record GetProductsByCategoryQuery(int CategoryId) : IRequest<IEnumerable<ProductDto>>;
