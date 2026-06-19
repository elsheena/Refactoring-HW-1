using PersonalFinanceCli.Domain.ValueObjects;

namespace PersonalFinanceCli.Presentation.Parsing;

public abstract record ParsedCommand;

public sealed record CardAddCommand(string Name, string Currency, decimal? InitialBalance) : ParsedCommand;

public sealed record CardListCommand : ParsedCommand;

public sealed record CardSetDefaultCommand(int CardId) : ParsedCommand;

public sealed record TransactionAddCommand(
    TransactionType Type,
    decimal Amount,
    string Category,
    int? CardId,
    DateOnly? Date,
    string? Note) : ParsedCommand;

public sealed record LimitSetCommand(decimal Amount) : ParsedCommand;

public sealed record LimitShowCommand : ParsedCommand;

public sealed record ReportDayCommand(DateOnly? Date) : ParsedCommand;
