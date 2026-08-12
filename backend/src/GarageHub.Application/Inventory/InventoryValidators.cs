using FluentValidation;
using GarageHub.Contracts.Inventory;
using GarageHub.Domain.Inventory;

namespace GarageHub.Application.Inventory;

public sealed class CreateInventoryItemRequestValidator : AbstractValidator<CreateInventoryItemRequest>
{
    public CreateInventoryItemRequestValidator()
    {
        RuleFor(request => request.Name).NotEmpty().MaximumLength(200);
        RuleFor(request => request.PartNumber).MaximumLength(100);
        RuleFor(request => request.Category).MaximumLength(100);
        RuleFor(request => request.PurchasePrice).GreaterThanOrEqualTo(0);
        RuleFor(request => request.SellingPrice).GreaterThanOrEqualTo(request => request.PurchasePrice);
        RuleFor(request => request.QuantityOnHand).GreaterThanOrEqualTo(0);
        RuleFor(request => request.MinimumQuantity).GreaterThanOrEqualTo(0);
        RuleFor(request => request.Location).MaximumLength(100);
    }
}

public sealed class UpdateInventoryItemRequestValidator : AbstractValidator<UpdateInventoryItemRequest>
{
    public UpdateInventoryItemRequestValidator()
    {
        RuleFor(request => request.Name).NotEmpty().MaximumLength(200);
        RuleFor(request => request.PartNumber).MaximumLength(100);
        RuleFor(request => request.Category).MaximumLength(100);
        RuleFor(request => request.PurchasePrice).GreaterThanOrEqualTo(0);
        RuleFor(request => request.SellingPrice).GreaterThanOrEqualTo(request => request.PurchasePrice);
        RuleFor(request => request.MinimumQuantity).GreaterThanOrEqualTo(0);
        RuleFor(request => request.Location).MaximumLength(100);
    }
}

public sealed class CreateStockMovementRequestValidator : AbstractValidator<CreateStockMovementRequest>
{
    public CreateStockMovementRequestValidator()
    {
        RuleFor(request => request.Type).NotEmpty().Must(type => Enum.TryParse<StockMovementType>(type, true, out _));
        RuleFor(request => request.Quantity).NotEqual(0);
        RuleFor(request => request.Quantity).GreaterThan(0).When(request => !request.Type.Equals("Correction", StringComparison.OrdinalIgnoreCase));
        RuleFor(request => request.Reason).MaximumLength(1000);
    }
}

public sealed class CreateSupplierRequestValidator : AbstractValidator<CreateSupplierRequest>
{
    public CreateSupplierRequestValidator()
    {
        RuleFor(request => request.Name).NotEmpty().MaximumLength(200);
        RuleFor(request => request.Email).EmailAddress().MaximumLength(255).When(request => !string.IsNullOrWhiteSpace(request.Email));
        RuleFor(request => request.PhoneNumber).MaximumLength(50);
        RuleFor(request => request.Address).MaximumLength(255);
        RuleFor(request => request.Notes).MaximumLength(2000);
    }
}

public sealed class UseInventoryItemRequestValidator : AbstractValidator<UseInventoryItemRequest>
{
    public UseInventoryItemRequestValidator()
    {
        RuleFor(request => request.InventoryItemId).NotEmpty();
        RuleFor(request => request.Quantity).GreaterThan(0);
    }
}
