using PersonalFinanceCli.Domain.Entities;
using PersonalFinanceCli.Domain.ValueObjects;

namespace PersonalFinanceCli.Application.Repositories;

public interface ICardRepository
{
    IReadOnlyList<Card> GetAll();

    Card? GetById(int id);

    Card? GetDefault();

    Card? GetDefaultByDataStore();

    Card? GetFirst();

    Currency GetDefaultCurrency(Currency fallback = Currency.RUB);

    Card Add(Card card);

    void SetDefault(int cardId);
}
