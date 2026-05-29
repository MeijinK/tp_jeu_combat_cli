using CombatTourParTour.Domain.Enums;
using CombatTourParTour.Domain.ValueObjects;

namespace CombatTourParTour.Domain.Entites;

public class Ennemi : Personnage
{
    public TypeEnnemi Type { get; }

    public Ennemi(string nom, TypeEnnemi type, PointsDeVie pv, int force, int armure)
        : base(nom, pv, force, armure)
    {
        Type = type;
    }
}
