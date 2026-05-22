using ECommerce.Domain.Entities;
using ECommerce.Domain.Exceptions;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Queries.Handlers;

public class DeleteProductCommandHandler : IRequestHandler<DeleteProductCommand, Unit>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteProductCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Unit> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        var exists = await _unitOfWork.Products.ExistsAsync(request.Id);
        
        if (!exists)
            throw new NotFoundException(nameof(Product), request.Id);

        await _unitOfWork.Products.DeleteAsync(request.Id);
        await _unitOfWork.SaveChangesAsync();

        return Unit.Value;
    }
}
