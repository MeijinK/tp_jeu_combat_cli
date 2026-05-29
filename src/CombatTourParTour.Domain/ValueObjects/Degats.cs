namespace CombatTourParTour.Domain.ValueObjects;

public sealed class Degats
{
    public int Montant { get; }

    public TypeDegats Type { get; }

    public Degats(int montant, TypeDegats type)
    {
        if (montant < 0)
            throw new ArgumentOutOfRangeException(nameof(montant), "Le montant des dégâts ne peut pas être négatif.");

        Montant = montant;
        Type = type;
    }
}

public enum TypeDegats
{
    Physique,
    Magique
}
