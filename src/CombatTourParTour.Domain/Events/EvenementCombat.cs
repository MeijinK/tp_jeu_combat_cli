namespace CombatTourParTour.Domain.Events;

// Classe de base pour TOUS les événements émis pendant un combat

public abstract class EvenementCombat
{
    public DateTime Horodatage { get; }

    protected EvenementCombat()
    {
        Horodatage = DateTime.Now;
    }

    public abstract string Resume();
}
