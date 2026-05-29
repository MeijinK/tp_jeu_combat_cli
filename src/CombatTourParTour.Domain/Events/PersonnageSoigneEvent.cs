using CombatTourParTour.Domain.Entites;

namespace CombatTourParTour.Domain.Events;

// Émis par SoinAction quand le héros se soigne

public sealed class PersonnageSoigneEvent : EvenementCombat
{
    public IPersonnage Personnage { get; }

    public int MontantRegenere { get; }

    public PersonnageSoigneEvent(IPersonnage personnage, int montantRegenere)
    {
        Personnage = personnage ?? throw new ArgumentNullException(nameof(personnage));
        if (montantRegenere < 0)
            throw new ArgumentOutOfRangeException(nameof(montantRegenere), "Le soin régénéré ne peut pas être négatif.");

        MontantRegenere = montantRegenere;
    }

    public override string Resume()
        => $"{Personnage.Nom} récupère {MontantRegenere} PV (PV : {Personnage.PointsDeVie.Actuels}/{Personnage.PointsDeVie.Maximum})";
}
