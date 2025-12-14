using Accounting.Domain.Enums;

namespace Accounting.Application.Reports.Dto;

public record TrialBalanceItemDto(
    Guid AccountId,
    string AccountCode,
    string AccountTitle,
    AccountNature Nature,
    decimal Debit,
    decimal Credit);
