using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Ledgers.Application.Ledgers.CreateLedger;
using Finance.Modules.Ledgers.Domain.Ledgers;
using Finance.Modules.Products.Application.Abstractions.Data;
using Finance.Modules.Products.Application.Products;
using Finance.Modules.Products.Domain.Products;
using Finance.Modules.Products.Domain.Sales;
using Finance.Modules.Receivables.Application.Customers;
using Finance.Modules.Receivables.Application.Receivables.CreateReceivable;
using MediatR;

namespace Finance.Modules.Products.Application.Sales.CreateSale;

public sealed class CreateSaleHandler : ICommandHandler<CreateSaleCommand, Guid>
{
    private readonly ISaleRepository _saleRepository;
    private readonly IProductRepository _productRepository;
    private readonly ILedgerRepository _ledgerRepository;
    private readonly ICustomerRepository _customerRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;
    private readonly ISender _sender;

    public CreateSaleHandler(
        ISaleRepository saleRepository,
        IProductRepository productRepository,
        ILedgerRepository ledgerRepository,
        ICustomerRepository customerRepository,
        IUnitOfWork unitOfWork,
        ICurrentTenant currentTenant,
        ISender sender)
    {
        _saleRepository = saleRepository;
        _productRepository = productRepository;
        _ledgerRepository = ledgerRepository;
        _customerRepository = customerRepository;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
        _sender = sender;
    }

    public async Task<Result<Guid>> Handle(CreateSaleCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        if (request.Items is null || request.Items.Count == 0)
        {
            return Result.Failure<Guid>(Error.Validation("Sale.EmptyItems", "Sale must have at least one item"));
        }

        Ledger? ledger = await _ledgerRepository.FindByIdAsync(tenantId, request.LedgerId, cancellationToken);
        if (ledger is null)
        {
            return Result.Failure<Guid>(Error.NotFound("Ledger.NotFound", "Ledger not found"));
        }

        Finance.Modules.Receivables.Domain.Customers.Customer? customer = await _customerRepository.FindByIdAsync(tenantId, request.CustomerId, cancellationToken);
        if (customer is null)
        {
            return Result.Failure<Guid>(Error.NotFound("Customer.NotFound", "Customer not found"));
        }

        bool isDebt = request.PaymentType == 1;
        var sale = Sale.Create(
            tenantId,
            request.CustomerId,
            request.LedgerId,
            request.OccurredAtUtc,
            isDebt ? SalePaymentType.Debt : SalePaymentType.Cash,
            request.Notes);

        foreach (SaleItemRequest itemReq in request.Items)
        {
            Product? product = await _productRepository.FindByIdAsync(tenantId, itemReq.ProductId, cancellationToken);
            if (product is null)
            {
                return Result.Failure<Guid>(Error.NotFound("Product.NotFound", $"Product {itemReq.ProductId} not found"));
            }

            if (product.StockQuantity < itemReq.Quantity)
            {
                return Result.Failure<Guid>(Error.Validation("Sale.InsufficientStock", $"Insufficient stock for product {product.Name}. Available: {product.StockQuantity}"));
            }

            sale.AddItem(itemReq.ProductId, itemReq.Quantity, itemReq.UnitPrice);
            product.AdjustStock(-itemReq.Quantity);
        }

        await _saleRepository.AddAsync(sale, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        if (isDebt)
        {
            DateOnly dueDate = DateOnly.FromDateTime(request.OccurredAtUtc.AddDays(30));
            Result<Guid> receivableResult = await _sender.Send(
                new CreateReceivableCommand(
                    request.LedgerId,
                    request.CustomerId,
                    $"Venda {sale.Id:N}",
                    sale.TotalAmount,
                    dueDate,
                    request.OccurredAtUtc),
                cancellationToken);

            if (receivableResult.IsFailure)
            {
                return Result.Failure<Guid>(receivableResult.Error!);
            }

            sale.SetReceivableId(receivableResult.Value);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        return Result.Success(sale.Id);
    }
}
