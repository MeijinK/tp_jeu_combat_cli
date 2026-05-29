using CombatTourParTour.Application.Combat;
using CombatTourParTour.Domain.Events;

namespace CombatTourParTour.Application.Etats;

public sealed class EntreVaguesState : IEtatCombat
{
    public const double POURCENTAGE_RESTAURATION = 0.20;

    public string Nom => "EntreVagues";

    private readonly IInteractionJoueur _ui;
    private readonly EtatsRegistry _etats;

    public EntreVaguesState(IInteractionJoueur ui, EtatsRegistry etats)
    {
        _ui = ui ?? throw new ArgumentNullException(nameof(ui));
        _etats = etats ?? throw new ArgumentNullException(nameof(etats));
    }

    public void Entrer(CombatSession session)
    {
        session.AvancerVague();

        _ui.AfficherEntreVagues(session.VagueCourante.Numero, session.Vagues.Count);

        var pvAvant = session.Heros.PointsDeVie.Actuels;
        var montant = MontantRestauration(session.Heros.PointsDeVie.Maximum);
        session.Heros.Soigner(montant);
        var regeneres = session.Heros.PointsDeVie.Actuels - pvAvant;

        if (regeneres > 0)
            session.Publisher.Publier(new PersonnageSoigneEvent(session.Heros, regeneres));

        _ui.Pause();
    }

    public void Executer(CombatSession session)
    {
        session.TransitionnerVers(_etats.TourJoueur);
    }

    public void Sortir(CombatSession session) { }

    private static int MontantRestauration(int pvMax)
        => (int)Math.Ceiling(pvMax * POURCENTAGE_RESTAURATION);
}
