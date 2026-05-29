using CombatTourParTour.Domain.ValueObjects;

namespace CombatTourParTour.Domain.Entites;


public abstract class Personnage : IPersonnage
{
    public string Nom { get; }
    public PointsDeVie PointsDeVie { get; protected set; }
    public int Force { get; }
    public int Armure { get; }

    public bool EstVivant => !PointsDeVie.EstMort;

    protected Personnage(string nom, PointsDeVie pv, int force, int armure)
    {
        if (string.IsNullOrWhiteSpace(nom))
            throw new ArgumentException("Le nom d'un personnage ne peut pas être vide.", nameof(nom));
        if (pv is null)
            throw new ArgumentNullException(nameof(pv));
        if (force < 0)
            throw new ArgumentOutOfRangeException(nameof(force), "La force ne peut pas être négative.");
        if (armure < 0 || armure > 100)
            throw new ArgumentOutOfRangeException(nameof(armure), "L'armure doit être entre 0 et 100.");

        Nom = nom;
        PointsDeVie = pv;
        Force = force;
        Armure = armure;
    }

    public void SubirDegats(int montant)
    {
        PointsDeVie = PointsDeVie.SubirDegats(montant);
    }

    public void Soigner(int montant)
    {
        PointsDeVie = PointsDeVie.Soigner(montant);
    }

    public virtual void NotifierFinDeTour() { }
}
