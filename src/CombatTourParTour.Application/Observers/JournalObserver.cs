using CombatTourParTour.Domain.Events;

namespace CombatTourParTour.Application.Observers;

public sealed class JournalObserver : ICombatObserver
{
    private readonly List<EvenementCombat> _historique = new();
    public IReadOnlyList<EvenementCombat> Historique => _historique;

    public void SurEvenement(EvenementCombat evenement)
    {
        if (evenement is null)
            throw new ArgumentNullException(nameof(evenement));

        _historique.Add(evenement);
    }

    public IReadOnlyList<EvenementCombat> DerniersEvenements(int n = 10)
    {
        if (n < 0)
            throw new ArgumentOutOfRangeException(nameof(n), "Le nombre demandé ne peut pas être négatif.");
        if (n == 0 || _historique.Count == 0)
            return Array.Empty<EvenementCombat>();
        if (n >= _historique.Count)
            return _historique.AsReadOnly();

        return _historique.GetRange(_historique.Count - n, n).AsReadOnly();
    }
}
