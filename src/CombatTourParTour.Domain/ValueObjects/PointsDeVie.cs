namespace CombatTourParTour.Domain.ValueObjects;

public sealed class PointsDeVie
{
    public int Actuels { get; }

    public int Maximum { get; }

    // evite de répéter "pv.Actuels <= 0" partout.
    public bool EstMort => Actuels == 0;

    public PointsDeVie(int actuels, int maximum)
    {
        if (maximum <= 0)
            throw new ArgumentOutOfRangeException(nameof(maximum), "Le maximum doit être strictement positif.");
        if (actuels < 0)
            throw new ArgumentOutOfRangeException(nameof(actuels), "Les PV courants ne peuvent pas être négatifs.");
        if (actuels > maximum)
            throw new ArgumentOutOfRangeException(nameof(actuels), "Les PV courants ne peuvent pas dépasser le maximum.");

        Actuels = actuels;
        Maximum = maximum;
    }

    public PointsDeVie SubirDegats(int montant)
    {
        if (montant < 0)
            throw new ArgumentOutOfRangeException(nameof(montant), "Les dégâts subis ne peuvent pas être négatifs.");

        var nouveaux = Math.Max(0, Actuels - montant);
        return new PointsDeVie(nouveaux, Maximum);
    }

    public PointsDeVie Soigner(int montant)
    {
        if (montant < 0)
            throw new ArgumentOutOfRangeException(nameof(montant), "Le montant à soigner ne peut pas être négatif.");

        var nouveaux = Math.Min(Maximum, Actuels + montant);
        return new PointsDeVie(nouveaux, Maximum);
    }
}
