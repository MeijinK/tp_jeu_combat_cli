namespace CombatTourParTour.Domain.ValueObjects;

public sealed class Cooldown
{
    public int Restant { get; }

    public bool EstPret => Restant == 0;

    public Cooldown(int restant)
    {
        if (restant < 0)
            throw new ArgumentOutOfRangeException(nameof(restant), "Le cooldown restant ne peut pas être négatif.");

        Restant = restant;
    }

    public Cooldown Decrementer()
    {
        var nouveau = Math.Max(0, Restant - 1);
        return new Cooldown(nouveau);
    }

    public Cooldown Reinitialiser(int duree)
    {
        if (duree < 0)
            throw new ArgumentOutOfRangeException(nameof(duree), "La durée d'un cooldown ne peut pas être négative.");

        return new Cooldown(duree);
    }
}
