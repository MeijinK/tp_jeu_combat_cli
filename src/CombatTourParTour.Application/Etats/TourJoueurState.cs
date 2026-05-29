using CombatTourParTour.Application.Actions;
using CombatTourParTour.Application.Combat;
using CombatTourParTour.Application.Observers;
using CombatTourParTour.Domain.Entites;
using CombatTourParTour.Domain.Events;

namespace CombatTourParTour.Application.Etats;

public sealed class TourJoueurState : IEtatCombat
{
    public string Nom => "TourJoueur";

    private readonly IInteractionJoueur _ui;
    private readonly IReadOnlyList<ICombatAction> _actionsHero;
    private readonly JournalObserver _journal;
    private readonly EtatsRegistry _etats;

    public TourJoueurState(
        IInteractionJoueur ui,
        IReadOnlyList<ICombatAction> actionsHero,
        JournalObserver journal,
        EtatsRegistry etats)
    {
        _ui = ui ?? throw new ArgumentNullException(nameof(ui));
        _actionsHero = actionsHero ?? throw new ArgumentNullException(nameof(actionsHero));
        _journal = journal ?? throw new ArgumentNullException(nameof(journal));
        _etats = etats ?? throw new ArgumentNullException(nameof(etats));

        if (_actionsHero.Count == 0)
            throw new ArgumentException("Le héros doit avoir au moins une action.", nameof(actionsHero));
    }

    public void Entrer(CombatSession session) { }

    public void Executer(CombatSession session)
    {
        ICombatAction actionChoisie = SaisirActionAvecJournal(session);
        IPersonnage cible = ChoisirCible(actionChoisie, session);

        actionChoisie.Executer(session.Heros, cible);
        session.Heros.NotifierFinDeTour();

        TransitionnerApresAction(session);
    }

    public void Sortir(CombatSession session) { }

    private ICombatAction SaisirActionAvecJournal(CombatSession session)
    {
        while (true)
        {
            _ui.AfficherEtatCombat(session);

            var dispos = ActionsDisponibles(session);
            var choix = _ui.DemanderAction(dispos);

            if (choix is null)
            {
                _ui.AfficherJournal(_journal.DerniersEvenements());
                continue;
            }

            return choix;
        }
    }

    private IReadOnlyList<ICombatAction> ActionsDisponibles(CombatSession session)
    {
        var cibleTemoin = session.VagueCourante.EnnemisVivants.First();
        return _actionsHero.Where(a => a.PeutExecuter(session.Heros, cibleTemoin)).ToList();
    }

    private IPersonnage ChoisirCible(ICombatAction action, CombatSession session)
    {
        if (action.CibleEstSoi)
            return session.Heros;

        var ennemis = session.VagueCourante.EnnemisVivants.ToList();
        return ennemis.Count == 1 ? ennemis[0] : _ui.DemanderCible(ennemis);
    }

    private void TransitionnerApresAction(CombatSession session)
    {
        if (!session.Heros.EstVivant)
        {
            session.TransitionnerVers(_etats.Defaite);
            return;
        }

        if (session.VagueCourante.EstTerminee)
        {
            session.Publisher.Publier(new VagueTermineeEvent(
                session.VagueCourante.Numero, session.Vagues.Count));

            session.TransitionnerVers(session.EstDerniereVague
                ? _etats.Victoire
                : _etats.EntreVagues);
            return;
        }

        session.TransitionnerVers(_etats.TourEnnemi);
    }
}
