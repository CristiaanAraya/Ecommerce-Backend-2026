using ECommerce.Application.DTOs;
using MediatR;

namespace ECommerce.Application.Queries;

public record UpdateProductCommand(int Id, CreateProductDto Dto) : IRequest<Unit>;
