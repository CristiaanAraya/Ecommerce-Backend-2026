using ECommerce.Application.DTOs;
using MediatR;

namespace ECommerce.Application.Queries;

public record GetProductQuery(int Id) : IRequest<ProductDto>;
