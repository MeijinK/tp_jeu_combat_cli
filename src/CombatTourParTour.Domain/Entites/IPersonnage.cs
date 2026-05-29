using CombatTourParTour.Domain.ValueObjects;

namespace CombatTourParTour.Domain.Entites;

public interface IPersonnage
{
    string Nom { get; }

    PointsDeVie PointsDeVie { get; }

    int Force { get; }

    int Armure { get; }

    bool EstVivant { get; }

    void SubirDegats(int montant);

    void Soigner(int montant);

    void NotifierFinDeTour();
}
