using CombatTourParTour.Domain.Entites;
using CombatTourParTour.Domain.ValueObjects;

namespace CombatTourParTour.Application.Services;


public sealed class CalculateurDegats
{
    // Pourcentage d'armure ignoré par les dégâts magiques. 50% pour l'Éclair du Mage
    public const double POURCENTAGE_ARMURE_IGNOREE_MAGIQUE = 0.5;

    public const int MULTIPLICATEUR_CRITIQUE = 2;

    // Calcule les dégâts à appliquer effectivement à la cible.
    // - Physique : montant × (1 − armure/100)
    // - Magique  : montant × (1 − (armure × 0.5)/100)
    // - Critique : résultat × 2 
    public int Calculer(Degats degats, IPersonnage cible, bool estCritique = false)
    {
        if (degats is null)
            throw new ArgumentNullException(nameof(degats));
        if (cible is null)
            throw new ArgumentNullException(nameof(cible));

        double armureEffective = degats.Type == TypeDegats.Magique
            ? cible.Armure * (1.0 - POURCENTAGE_ARMURE_IGNOREE_MAGIQUE)
            : cible.Armure;

        double facteurReduction = armureEffective / 100.0;
        double apresArmure = degats.Montant * (1.0 - facteurReduction);

        int multiplicateur = estCritique ? MULTIPLICATEUR_CRITIQUE : 1;
        var resultat = (int)Math.Round(apresArmure * multiplicateur, MidpointRounding.AwayFromZero);

        return Math.Max(0, resultat);
    }
}
