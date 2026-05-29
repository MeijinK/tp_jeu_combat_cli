using CombatTourParTour.Application.Combat;

namespace CombatTourParTour.Application.Etats;

public sealed class VictoireState : IEtatCombat
{
    public string Nom => "Victoire";

    private readonly IInteractionJoueur _ui;

    public VictoireState(IInteractionJoueur ui)
    {
        _ui = ui ?? throw new ArgumentNullException(nameof(ui));
    }

    public void Entrer(CombatSession session)
    {
        _ui.AfficherFinDePartie(victoire: true);
        session.Terminer(victoire: true);
    }

    public void Executer(CombatSession session) { }
    public void Sortir(CombatSession session) { }
}
