using CombatTourParTour.Domain.Events;

namespace CombatTourParTour.Application.Observers;

// Observer pour recevoir les événements de combat et les diffuser à tous les observers abonnés.

public sealed class CombatEventPublisher
{
    private readonly List<ICombatObserver> _observers = new();

    public void Abonner(ICombatObserver observer)
    {
        if (observer is null)
            throw new ArgumentNullException(nameof(observer));
        if (_observers.Contains(observer))
            return;

        _observers.Add(observer);
    }

    public void Desabonner(ICombatObserver observer)
    {
        if (observer is null)
            throw new ArgumentNullException(nameof(observer));

        _observers.Remove(observer);
    }

    public void Publier(EvenementCombat evenement)
    {
        if (evenement is null)
            throw new ArgumentNullException(nameof(evenement));

        foreach (var observer in _observers.ToList())
        {
            observer.SurEvenement(evenement);
        }
    }
}
