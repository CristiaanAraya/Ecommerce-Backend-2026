using ECommerce.Application.DTOs;
using MediatR;

namespace ECommerce.Application.Queries;

public record DeleteProductCommand(int Id) : IRequest<Unit>;
