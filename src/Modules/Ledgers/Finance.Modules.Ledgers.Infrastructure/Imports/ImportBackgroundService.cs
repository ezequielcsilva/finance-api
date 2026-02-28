using Finance.Common.Application.Tenancy;
using Finance.Modules.Ledgers.Application.Abstractions.Data;
using Finance.Modules.Ledgers.Application.Accounts.CreateAccount;
using Finance.Modules.Ledgers.Application.Imports;
using Finance.Modules.Ledgers.Application.Transactions.CreateTransaction;
using Finance.Modules.Ledgers.Domain;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Finance.Modules.Ledgers.Infrastructure.Imports;

internal sealed class ImportBackgroundService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<ImportBackgroundService> _logger;

    public ImportBackgroundService(IServiceProvider serviceProvider, ILogger<ImportBackgroundService> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Import background service started");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using IServiceScope scope = _serviceProvider.CreateScope();

                IBackgroundImportQueue queue = scope.ServiceProvider.GetRequiredService<IBackgroundImportQueue>();
                ImportQueueItem item = await queue.ReadAsync(stoppingToken).ConfigureAwait(false);

                using IServiceScope processingScope = _serviceProvider.CreateScope();
                IScopedTenantContext scopedTenantContext = processingScope.ServiceProvider.GetRequiredService<IScopedTenantContext>();
                scopedTenantContext.Set(item.TenantId);

                IImportCsvParser csvParser = processingScope.ServiceProvider.GetRequiredService<IImportCsvParser>();
                IImportOfxParser ofxParser = processingScope.ServiceProvider.GetRequiredService<IImportOfxParser>();
                IAccountRepository accountRepository = processingScope.ServiceProvider.GetRequiredService<IAccountRepository>();
                ITransactionRepository transactionRepository = processingScope.ServiceProvider.GetRequiredService<ITransactionRepository>();
                IUnitOfWork unitOfWork = processingScope.ServiceProvider.GetRequiredService<IUnitOfWork>();

                Account? account = await accountRepository.FindByIdAsync(item.TenantId, item.AccountId, stoppingToken).ConfigureAwait(false);
                if (account is null)
                {
                    _logger.LogWarning(
                        "Import skipped: account not found. TenantId: {TenantId}, AccountId: {AccountId}, FileName: {FileName}",
                        item.TenantId,
                        item.AccountId,
                        item.FileName);
                    continue;
                }

                IReadOnlyList<ImportTransactionDraft> drafts = Path.GetExtension(item.FileName).Equals(".ofx", StringComparison.OrdinalIgnoreCase)
                    ? ofxParser.Parse(item.Content)
                    : csvParser.Parse(item.Content, item.ColumnMapping);
                if (drafts.Count == 0)
                {
                    if (_logger.IsEnabled(LogLevel.Information))
                    {
                        _logger.LogInformation(
                            "Import parsed zero transactions. TenantId: {TenantId}, AccountId: {AccountId}, FileName: {FileName}",
                            item.TenantId,
                            item.AccountId,
                            item.FileName);
                    }
                    continue;
                }

                Guid? defaultCategoryId = item.DefaultCategoryId;
                int created = 0;
                int skipped = 0;

                foreach (ImportTransactionDraft draft in drafts)
                {
                    bool alreadyExists = await transactionRepository.ExistsMatchingAsync(
                        item.TenantId,
                        item.AccountId,
                        DateOnly.FromDateTime(draft.OccurredAtUtc),
                        draft.Amount,
                        draft.Description,
                        stoppingToken)
                        .ConfigureAwait(false);
                    if (alreadyExists)
                    {
                        skipped++;
                        continue;
                    }

                    Guid? categoryId = draft.CategoryId ?? defaultCategoryId;
                    var transaction = Transaction.Create(
                        item.TenantId,
                        item.AccountId,
                        draft.Amount,
                        draft.Description,
                        draft.OccurredAtUtc,
                        categoryId);

                    await transactionRepository.AddAsync(transaction, stoppingToken).ConfigureAwait(false);
                    created++;
                }

                await unitOfWork.SaveChangesAsync(stoppingToken).ConfigureAwait(false);

                if (_logger.IsEnabled(LogLevel.Information))
                {
                    _logger.LogInformation(
                        "Import processed. TenantId: {TenantId}, AccountId: {AccountId}, Created: {Created}, Skipped (duplicate): {Skipped}, FileName: {FileName}",
                        item.TenantId,
                        item.AccountId,
                        created,
                        skipped,
                        item.FileName);
                }
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing import queue item");
            }
        }

        _logger.LogInformation("Import background service stopped");
    }
}
