using CombatTourParTour.Application.Observers;
using CombatTourParTour.Domain.Entites;
using CombatTourParTour.Domain.Events;

namespace CombatTourParTour.Application.Actions;

// Classe pour l'action de soin

public sealed class SoinAction : ICombatAction
{
    public const int MONTANT_SOIN = 25;
    public const int SOINS_PAR_COMBAT = 2;  // utilisé à l'initialisation du héros

    private readonly CombatEventPublisher _publisher;

    public string Nom => "Se soigner";
    public bool CibleEstSoi => true;

    public SoinAction(CombatEventPublisher publisher)
    {
        _publisher = publisher;
    }

    public bool PeutExecuter(IPersonnage executant, IPersonnage cible)
        => executant is Heros heros
           && heros.EstVivant
           && heros.SoinsRestants > 0;

    public void Executer(IPersonnage executant, IPersonnage cible)
    {
        if (!PeutExecuter(executant, cible))
            throw new InvalidOperationException("Soin indisponible (aucune charge restante ou héros KO).");

        var heros = (Heros)executant;

        // Calculer le montant RÉELLEMENT régénéré (peut être < MONTANT_SOIN
        // si on touche le cap des PV max).
        var pvAvant = heros.PointsDeVie.Actuels;
        heros.Soigner(MONTANT_SOIN);
        var pvApres = heros.PointsDeVie.Actuels;
        var vraiMontant = pvApres - pvAvant;

        heros.ConsommerUnSoin();

        _publisher.Publier(new PersonnageSoigneEvent(heros, vraiMontant));
    }
}
