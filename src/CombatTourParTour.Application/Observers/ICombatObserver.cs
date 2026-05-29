using CombatTourParTour.Domain.Events;

namespace CombatTourParTour.Application.Observers;

public interface ICombatObserver
{
    // L'observer peut switch sur le type concret (DegatsInfligesEvent, ...).
    void SurEvenement(EvenementCombat evenement);
}
