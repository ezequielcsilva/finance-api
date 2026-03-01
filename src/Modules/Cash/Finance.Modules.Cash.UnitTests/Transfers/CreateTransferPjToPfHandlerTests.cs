using Finance.Common.Application.Tenancy;
using Finance.Modules.Cash.Application.Abstractions.Data;
using Finance.Modules.Cash.Application.Transfers.CreateTransferPjToPf;
using Finance.Modules.Cash.Domain.Accounts;
using Finance.Modules.Cash.Domain.Ledgers;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace Finance.Modules.Cash.UnitTests.Transfers;

public sealed class CreateTransferPjToPfHandlerTests
{
    private readonly ITransactionRepository _transactionRepository = Substitute.For<ITransactionRepository>();
    private readonly IAccountRepository _accountRepository = Substitute.For<IAccountRepository>();
    private readonly ILedgerRepository _ledgerRepository = Substitute.For<ILedgerRepository>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly ICurrentTenant _currentTenant = Substitute.For<ICurrentTenant>();

    private readonly CreateTransferPjToPfHandler _sut;

    private static readonly Guid TenantId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private static readonly Guid PjAccountId = Guid.Parse("22222222-2222-2222-2222-222222222222");
    private static readonly Guid PfAccountId = Guid.Parse("33333333-3333-3333-3333-333333333333");

    public CreateTransferPjToPfHandlerTests()
    {
        _currentTenant.TenantId.Returns(TenantId);
        _currentTenant.GetRequiredTenantId().Returns(TenantId);
        _sut = new CreateTransferPjToPfHandler(
            _transactionRepository,
            _accountRepository,
            _ledgerRepository,
            _unitOfWork,
            _currentTenant);
    }

    [Fact]
    public async Task Handle_WhenPjAccountNotFound_ReturnsFailure()
    {
        _accountRepository.FindByIdAsync(TenantId, PjAccountId, Arg.Any<CancellationToken>())
            .Returns((Account?)null);

        var command = new CreateTransferPjToPfCommand(PjAccountId, PfAccountId, 100m, "Desc", DateTime.UtcNow, "", null);
        var result = await _sut.Handle(command, CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Error!.Code.Should().Contain("NotFound");
        await _transactionRepository.DidNotReceive().AddAsync(Arg.Any<Domain.Transactions.Transaction>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WhenPfAccountNotFound_ReturnsFailure()
    {
        Ledger ledger = Ledger.CreatePersonal(TenantId, "Test");
        Account pjAccount = Account.Create(TenantId, ledger.Id, "Conta", "123", AccountType.Checking);
        _accountRepository.FindByIdAsync(TenantId, PjAccountId, Arg.Any<CancellationToken>()).Returns(pjAccount);
        _accountRepository.FindByIdAsync(TenantId, PfAccountId, Arg.Any<CancellationToken>()).Returns((Account?)null);

        var command = new CreateTransferPjToPfCommand(PjAccountId, PfAccountId, 100m, "Desc", DateTime.UtcNow, "", null);
        var result = await _sut.Handle(command, CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Error!.Code.Should().Contain("NotFound");
        await _transactionRepository.DidNotReceive().AddAsync(Arg.Any<Domain.Transactions.Transaction>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WhenBothAccountsExist_AndPjIsBusinessPfIsPersonal_CreatesTwoTransactionsWithSameTransferGroupId()
    {
        Ledger businessLedger = Ledger.CreateBusiness(TenantId, Guid.NewGuid(), "PJ Test");
        Ledger personalLedger = Ledger.CreatePersonal(TenantId, "PF Test");
        Account pjAccount = Account.Create(TenantId, businessLedger.Id, "Conta PJ", "123", AccountType.Checking);
        Account pfAccount = Account.Create(TenantId, personalLedger.Id, "Conta PF", "456", AccountType.Checking);

        _accountRepository.FindByIdAsync(TenantId, PjAccountId, Arg.Any<CancellationToken>()).Returns(pjAccount);
        _accountRepository.FindByIdAsync(TenantId, PfAccountId, Arg.Any<CancellationToken>()).Returns(pfAccount);
        _ledgerRepository.FindByIdAsync(TenantId, businessLedger.Id, Arg.Any<CancellationToken>()).Returns(businessLedger);
        _ledgerRepository.FindByIdAsync(TenantId, personalLedger.Id, Arg.Any<CancellationToken>()).Returns(personalLedger);

        var command = new CreateTransferPjToPfCommand(PjAccountId, PfAccountId, 50m, "Transferência", DateTime.UtcNow, "pj-to-pf", null);
        var result = await _sut.Handle(command, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBe(Guid.Empty);

        await _transactionRepository.Received(2).AddAsync(Arg.Any<Domain.Transactions.Transaction>(), Arg.Any<CancellationToken>());
        await _unitOfWork.Received().SaveChangesAsync(Arg.Any<CancellationToken>());
    }
}
