using PersonalFinanceCli.Application.Repositories;
using PersonalFinanceCli.Application.Services;
using PersonalFinanceCli.Domain.Services;
using PersonalFinanceCli.Domain.ValueObjects;
using PersonalFinanceCli.Presentation.Parsing;
using System;
using System.Globalization;
using System.Linq;

namespace PersonalFinanceCli.Presentation.Rendering;

public sealed class ConsolePrompter
{
    private readonly IConsole _console;
    private readonly ICardRepository _cardRepository;
    private readonly CushionService _cushionService;

    public ConsolePrompter(IConsole console, ICardRepository cardRepository, CushionService cushionService)
    {
        _console = console;
        _cardRepository = cardRepository;
        _cushionService = cushionService;
    }

    public string AskRequiredText(string? seed, string prompt)
    {
        var current = seed;
        while (true)
        {
            if (current == null)
            {
                _console.Write($"{prompt} ");
                current = ReadWizardAnswer();
            }

            if (string.Equals(current, "cancel", StringComparison.OrdinalIgnoreCase))
            {
                throw new WizardCancelledException();
            }

            if (!string.IsNullOrWhiteSpace(current))
            {
                return current;
            }

            _console.WriteLine("Error: Value is required.");
            current = null;
        }
    }

    public decimal AskRequiredDecimal(string? seed, string prompt)
    {
        var current = seed;
        while (true)
        {
            if (current == null)
            {
                _console.Write($"{prompt} ");
                current = ReadWizardAnswer();
            }

            if (string.Equals(current, "cancel", StringComparison.OrdinalIgnoreCase))
            {
                throw new WizardCancelledException();
            }

            if (DecimalParser.TryParseFlexibleDecimal(current, out var value))
            {
                return value;
            }

            _console.WriteLine("Error: Invalid decimal.");
            current = null;
        }
    }

    public decimal? AskOptionalDecimal(string? seed, string prompt)
    {
        var current = seed;
        while (true)
        {
            if (current == null)
            {
                _console.Write($"{prompt} ");
                current = ReadWizardAnswer();
            }

            if (string.Equals(current, "cancel", StringComparison.OrdinalIgnoreCase))
            {
                throw new WizardCancelledException();
            }

            if (string.IsNullOrWhiteSpace(current))
            {
                return null;
            }

            if (DecimalParser.TryParseFlexibleDecimal(current, out var value))
            {
                return value;
            }

            _console.WriteLine("Error: Invalid decimal.");
            current = null;
        }
    }

    public DateOnly? AskOptionalDate(string? seed, string prompt)
    {
        var current = seed;
        while (true)
        {
            if (current == null)
            {
                _console.Write($"{prompt} ");
                current = ReadWizardAnswer();
            }

            if (string.Equals(current, "cancel", StringComparison.OrdinalIgnoreCase))
            {
                throw new WizardCancelledException();
            }

            if (string.IsNullOrWhiteSpace(current))
            {
                return null;
            }

            if (DateOnly.TryParse(current, out var value))
            {
                return value;
            }

            _console.WriteLine("Error: Invalid date.");
            current = null;
        }
    }

    public int? ResolveCardWizard(string? seed, string prompt)
    {
        var current = seed;
        while (true)
        {
            if (current == null)
            {
                _console.Write($"{prompt} ");
                current = ReadWizardAnswer();
            }

            if (string.Equals(current, "cancel", StringComparison.OrdinalIgnoreCase))
            {
                throw new WizardCancelledException();
            }

            if (string.IsNullOrWhiteSpace(current))
            {
                return null;
            }

            var resolvedCardId = CardIdMapper.ResolveCardId(current.Trim());
            if (resolvedCardId.HasValue)
            {
                return resolvedCardId.Value;
            }

            var cards = _cardRepository.GetAll();
            var byExact = cards.FirstOrDefault(c => c.Name.Equals(current.Trim(), StringComparison.OrdinalIgnoreCase));
            if (byExact != null)
            {
                return byExact.Id;
            }

            var byContains = cards.Where(c => c.Name.Contains(current, StringComparison.OrdinalIgnoreCase)).ToList();
            if (byContains.Count == 1)
            {
                return byContains[0].Id;
            }

            _console.WriteLine("Error: Invalid card. Enter card id or card name.");
            current = null;
        }
    }

    public string AskCurrency(string? seed)
    {
        var current = seed;
        while (true)
        {
            if (current == null)
            {
                _console.Write("Currency (RUB/EUR)? ");
                current = ReadWizardAnswer();
            }

            if (string.Equals(current, "cancel", StringComparison.OrdinalIgnoreCase))
            {
                throw new WizardCancelledException();
            }

            if (Enum.TryParse<Currency>(current, true, out _))
            {
                return current;
            }

            _console.WriteLine("Error: Unknown currency. Allowed: RUB, EUR.");
            current = null;
        }
    }

    public bool AskYesNo(string prompt)
    {
        while (true)
        {
            _console.Write($"{prompt} ");
            var raw = _console.ReadLine();
            if (raw == null)
            {
                return false;
            }

            var value = raw.Trim();
            if (value.Equals("y", StringComparison.OrdinalIgnoreCase) || value.Equals("yes", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            if (value.Equals("n", StringComparison.OrdinalIgnoreCase) || value.Equals("no", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            _console.WriteLine("Error: Please answer y/n.");
        }
    }

    public bool AskYesNoDefaultYes(string prompt)
    {
        while (true)
        {
            _console.Write($"{prompt} ");
            var raw = _console.ReadLine();
            if (raw == null)
            {
                return false;
            }

            var value = raw.Trim();
            if (value.Length == 0)
            {
                return true;
            }

            if (value.Equals("y", StringComparison.OrdinalIgnoreCase) || value.Equals("yes", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            if (value.Equals("n", StringComparison.OrdinalIgnoreCase) || value.Equals("no", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            _console.WriteLine("Error: Please answer y/n.");
        }
    }

    public bool AskYesNoDefaultNo(string prompt)
    {
        while (true)
        {
            _console.Write($"{prompt} ");
            var raw = _console.ReadLine();
            if (raw == null)
            {
                return false;
            }

            var value = raw.Trim();
            if (value.Length == 0)
            {
                return false;
            }

            if (value.Equals("y", StringComparison.OrdinalIgnoreCase) || value.Equals("yes", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            if (value.Equals("n", StringComparison.OrdinalIgnoreCase) || value.Equals("no", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            _console.WriteLine("Error: Please answer y/n.");
        }
    }

    public bool AskYesNoWithCancel(string prompt, out bool canceled)
    {
        canceled = false;
        while (true)
        {
            _console.Write($"{prompt} ");
            var raw = _console.ReadLine();
            if (raw == null)
            {
                return false;
            }

            var value = raw.Trim();
            if (value.Equals("cancel", StringComparison.OrdinalIgnoreCase))
            {
                canceled = true;
                return false;
            }

            if (value.Length == 0)
            {
                return false;
            }

            if (value.Equals("y", StringComparison.OrdinalIgnoreCase) || value.Equals("yes", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            if (value.Equals("n", StringComparison.OrdinalIgnoreCase) || value.Equals("no", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            _console.WriteLine("Error: Please answer y/n.");
        }
    }

    public decimal? AskTransferAmount(decimal incomeAmount, string category)
    {
        while (true)
        {
            _console.Write("How much to transfer? (enter = default / percent like 25% or absolute amount) ");
            var raw = _console.ReadLine();
            if (raw == null || raw.Equals("cancel", StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            decimal amount;
            if (string.IsNullOrWhiteSpace(raw))
            {
                amount = _cushionService.DefaultTransferAmount(incomeAmount, category);
            }
            else if (raw.TrimEnd().EndsWith("%", StringComparison.Ordinal))
            {
                var pctRaw = raw.Trim()[..^1];
                if (!decimal.TryParse(pctRaw, CultureInfo.InvariantCulture, out var percent))
                {
                    _console.WriteLine("Error: Invalid transfer amount.");
                    continue;
                }

                amount = CushionService.Floor2(incomeAmount * percent / 100m);
            }
            else
            {
                if (!decimal.TryParse(raw.Trim(), CultureInfo.InvariantCulture, out var explicitAmount))
                {
                    _console.WriteLine("Error: Invalid transfer amount.");
                    continue;
                }

                amount = Math.Round(explicitAmount, 2, MidpointRounding.AwayFromZero);
            }

            if (amount <= 0m || amount > incomeAmount)
            {
                _console.WriteLine($"Error: Transfer amount must be > 0 and <= income ({UiMoneyFormatter.FormatMoneyShort(incomeAmount)} max).");
                continue;
            }

            return amount;
        }
    }

    private string ReadWizardAnswer()
    {
        var answer = _console.ReadLine();
        if (answer == null)
        {
            throw new WizardCancelledException();
        }

        return answer;
    }
}

public sealed class WizardCancelledException : Exception;
