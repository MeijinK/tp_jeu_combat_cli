using CombatTourParTour.Application.Combat;

namespace CombatTourParTour.Application.Etats;

public sealed class DefaiteState : IEtatCombat
{
    public string Nom => "Defaite";

    private readonly IInteractionJoueur _ui;

    public DefaiteState(IInteractionJoueur ui)
    {
        _ui = ui ?? throw new ArgumentNullException(nameof(ui));
    }

    public void Entrer(CombatSession session)
    {
        _ui.AfficherFinDePartie(victoire: false);
        session.Terminer(victoire: false);
    }

    public void Executer(CombatSession session) { }
    public void Sortir(CombatSession session) { }
}
