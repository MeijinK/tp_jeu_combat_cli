using CombatTourParTour.Domain.Entites;

namespace CombatTourParTour.Domain.Events;

// Émis chaque fois qu'un personnage inflige des dégâts à un autre

public sealed class DegatsInfligesEvent : EvenementCombat
{
    public IPersonnage Attaquant { get; }
    public IPersonnage Cible { get; }

    // Dégâts subis
    public int Montant { get; }

    public bool EstCritique { get; }

    public DegatsInfligesEvent(IPersonnage attaquant, IPersonnage cible, int montant, bool estCritique = false)
    {
        Attaquant = attaquant ?? throw new ArgumentNullException(nameof(attaquant));
        Cible = cible ?? throw new ArgumentNullException(nameof(cible));
        if (montant < 0)
            throw new ArgumentOutOfRangeException(nameof(montant), "Les dégâts infligés ne peuvent pas être négatifs.");

        Montant = montant;
        EstCritique = estCritique;
    }

    public override string Resume()
    {
        var suffixe = EstCritique ? " (CRITIQUE !)" : "";
        return $"{Attaquant.Nom} inflige {Montant} dégâts à {Cible.Nom}{suffixe}";
    }
}
