using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Ledgers.Application.Abstractions.Data;
using Finance.Modules.Ledgers.Application.Accounts.CreateAccount;
using Finance.Modules.Ledgers.Application.Categories;
using Finance.Modules.Ledgers.Application.Transactions.CreateTransaction;
using Finance.Modules.Ledgers.Domain;

namespace Finance.Modules.Ledgers.Application.CreditCards.PayCreditCard;

public sealed class PayCreditCardHandler : ICommandHandler<PayCreditCardCommand, Guid>
{
    private readonly IAccountRepository _accountRepository;
    private readonly ITransactionRepository _transactionRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly ICategorySeeder _categorySeeder;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;
    private readonly ICurrentUser _currentUser;

    public PayCreditCardHandler(
        IAccountRepository accountRepository,
        ITransactionRepository transactionRepository,
        ICategoryRepository categoryRepository,
        ICategorySeeder categorySeeder,
        IUnitOfWork unitOfWork,
        ICurrentTenant currentTenant,
        ICurrentUser currentUser)
    {
        _accountRepository = accountRepository;
        _transactionRepository = transactionRepository;
        _categoryRepository = categoryRepository;
        _categorySeeder = categorySeeder;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
        _currentUser = currentUser;
    }

    public async Task<Result<Guid>> Handle(PayCreditCardCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        Account? creditCardAccount = await _accountRepository.FindByIdAsync(tenantId, request.CreditCardAccountId, cancellationToken);
        if (creditCardAccount is null)
        {
            return Result.Failure<Guid>(Error.NotFound("Account.NotFound", "Credit card account not found"));
        }

        if (creditCardAccount.AccountType != AccountType.CreditCard)
        {
            return Result.Failure<Guid>(Error.Failure("Account.NotCreditCard", "Account is not a credit card"));
        }

        if (!creditCardAccount.PaymentAccountId.HasValue)
        {
            return Result.Failure<Guid>(Error.Failure("Account.NoPaymentAccount", "Credit card has no payment account configured"));
        }

        Account? paymentAccount = await _accountRepository.FindByIdAsync(tenantId, creditCardAccount.PaymentAccountId.Value, cancellationToken);
        if (paymentAccount is null)
        {
            return Result.Failure<Guid>(Error.NotFound("Account.NotFound", "Payment account not found"));
        }

        if (paymentAccount.LedgerId != creditCardAccount.LedgerId)
        {
            return Result.Failure<Guid>(Error.Failure("Account.LedgerMismatch", "Payment account must belong to the same ledger as the credit card"));
        }

        if (request.Amount <= 0)
        {
            return Result.Failure<Guid>(Error.Failure("PayCreditCard.InvalidAmount", "Amount must be positive"));
        }

        await _categorySeeder.EnsureSeededAsync(cancellationToken);

        Category? transferCategory = await _categoryRepository.FindByGroupNameAsync(
            tenantId,
            DefaultCategories.Transfers,
            TransferKind.CreditCardPayment,
            cancellationToken);

        if (transferCategory is null)
        {
            return Result.Failure<Guid>(Error.NotFound("Category.NotFound", "Transfer category for credit card payment not found"));
        }

        var transferGroupId = Guid.NewGuid();
        Guid actorUserId = _currentUser.UserId;
        string description = string.IsNullOrWhiteSpace(request.Description)
            ? "Pagamento fatura cartão"
            : request.Description;

        var debitTransaction = Transaction.CreateTransfer(
            tenantId,
            paymentAccount.Id,
            -request.Amount,
            $"Pagamento: {description}",
            request.OccurredAtUtc,
            transferGroupId,
            TransferKind.CreditCardPayment,
            transferCategory.Id,
            actorUserId);

        var creditTransaction = Transaction.CreateTransfer(
            tenantId,
            creditCardAccount.Id,
            request.Amount,
            $"Pagamento recebido: {description}",
            request.OccurredAtUtc,
            transferGroupId,
            TransferKind.CreditCardPayment,
            transferCategory.Id,
            actorUserId);

        await _transactionRepository.AddAsync(debitTransaction, cancellationToken);
        await _transactionRepository.AddAsync(creditTransaction, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(transferGroupId);
    }
}
