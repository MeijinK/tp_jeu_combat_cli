using CombatTourParTour.Domain.Entites;

namespace CombatTourParTour.Domain.Events;

// Émis quand un personnage passe à 0 PV (héros OU ennemi)

public sealed class PersonnageVaincuEvent : EvenementCombat
{
    public IPersonnage Personnage { get; }

    public PersonnageVaincuEvent(IPersonnage personnage)
    {
        Personnage = personnage ?? throw new ArgumentNullException(nameof(personnage));
    }

    public override string Resume() => $"{Personnage.Nom} est vaincu !";
}
