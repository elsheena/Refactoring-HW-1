using PersonalFinanceCli.Domain.Services;
using PersonalFinanceCli.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace PersonalFinanceCli.Presentation.Rendering;

public sealed class ReportPrinter
{
    private readonly TextWriter _writer;
    private readonly DailyReportService _dailyReportService;

    public ReportPrinter(TextWriter writer, DailyReportService dailyReportService)
    {
        _writer = writer;
        _dailyReportService = dailyReportService;
    }

    public void Print(DailyReport report)
    {
        PrintReport(report, useRoundPercent: false);
    }

    public void PrintDayUsingRepositories(DateOnly date)
    {
        var report = _dailyReportService.Generate(date);
        PrintReport(report, useRoundPercent: true);
    }

    private void PrintReport(DailyReport report, bool useRoundPercent)
    {
        _writer.WriteLine($"Date: {report.Date:yyyy-MM-dd}");
        _writer.WriteLine($"Income: {FormatMoney(report.Income, report.Currency)}");
        _writer.WriteLine($"Expense: {FormatMoney(report.Expense, report.Currency)}");
        PrintLimitFormatted(report.Expense, report.Limit?.Amount, report.Limit?.Currency ?? report.Currency, useRoundPercent);

        _writer.WriteLine("By category:");
        foreach (var pair in report.CategoryExpenses.OrderBy(x => x.Key, StringComparer.Ordinal))
        {
            _writer.WriteLine($"  {pair.Key}: {FormatMoney(pair.Value, report.Currency)}");
        }

        _writer.WriteLine("Cards:");
        foreach (var card in report.Cards.OrderBy(c => c.CardId))
        {
            var marker = card.IsDefault ? " (default)" : string.Empty;
            _writer.WriteLine($"  {card.CardName}{marker}: {FormatMoney(card.Balance, card.Currency)}");
        }
    }

    private void PrintLimitFormatted(decimal expense, decimal? limit, Currency currency, bool useRoundPercent)
    {
        if (limit.HasValue)
        {
            if (limit.Value <= 0)
            {
                _writer.WriteLine("Limit: (not set)");
                return;
            }

            int percent;
            if (useRoundPercent)
            {
                percent = limit.Value == 0m ? 0 : (int)Math.Round((expense / limit.Value) * 100m, MidpointRounding.AwayFromZero);
            }
            else
            {
                percent = (int)Math.Floor((expense / limit.Value) * 100m);
            }

            _writer.WriteLine($"Limit: {FormatMoney(limit.Value, currency)} ({percent}%)");
            return;
        }

        _writer.WriteLine("Limit: (not set)");
    }

    public static string FormatMoney(decimal amount, Currency currency)
    {
        return string.Create(CultureInfo.InvariantCulture, $"{amount:F2} {currency}");
    }
}
