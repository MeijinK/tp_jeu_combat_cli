using CombatTourParTour.Domain.Enums;
using CombatTourParTour.Domain.ValueObjects;

namespace CombatTourParTour.Domain.Entites;

public sealed class Heros : Personnage
{
    public ClasseHeros Classe { get; }

    public Cooldown CooldownCompetence { get; private set; }

    public int SoinsRestants { get; private set; }

    public Heros(string nom, ClasseHeros classe, PointsDeVie pv, int force, int armure, Cooldown cdInitial, int soinsMax)
        : base(nom, pv, force, armure)
    {
        if (cdInitial is null)
            throw new ArgumentNullException(nameof(cdInitial));
        if (soinsMax < 0)
            throw new ArgumentOutOfRangeException(nameof(soinsMax), "Le nombre de soins ne peut pas être négatif.");

        Classe = classe;
        CooldownCompetence = cdInitial;
        SoinsRestants = soinsMax;
    }

    public void ConsommerUnSoin()
    {
        if (SoinsRestants <= 0)
            throw new InvalidOperationException("Aucun soin restant pour ce combat.");

        SoinsRestants--;
    }

    public void DeclencherCooldown(int duree)
    {
        CooldownCompetence = CooldownCompetence.Reinitialiser(duree);
    }

    public override void NotifierFinDeTour()
    {
        CooldownCompetence = CooldownCompetence.Decrementer();
    }
}
