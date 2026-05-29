using CombatTourParTour.Application.Combat;
using CombatTourParTour.Application.Ia;
using CombatTourParTour.Domain.Entites;
using CombatTourParTour.Domain.Enums;

namespace CombatTourParTour.Application.Etats;

public sealed class TourEnnemiState : IEtatCombat
{
    public string Nom => "TourEnnemi";

    private readonly IInteractionJoueur _ui;
    private readonly IReadOnlyDictionary<TypeEnnemi, IIaStrategy> _iaParType;
    private readonly EtatsRegistry _etats;

    public TourEnnemiState(IInteractionJoueur ui, IReadOnlyDictionary<TypeEnnemi, IIaStrategy> iaParType, EtatsRegistry etats)
    {
        _ui = ui ?? throw new ArgumentNullException(nameof(ui));
        _iaParType = iaParType ?? throw new ArgumentNullException(nameof(iaParType));
        _etats = etats ?? throw new ArgumentNullException(nameof(etats));
    }

    public void Entrer(CombatSession session) { /* rien */ }

    public void Executer(CombatSession session)
    {
        foreach (var ennemi in session.VagueCourante.EnnemisVivants.ToList())
        {
            if (!session.Heros.EstVivant)
                break;

            var ia = IaPour(ennemi.Type);
            var action = ia.ChoisirAction(ennemi, session.Heros);
            action.Executer(ennemi, session.Heros);
            ennemi.NotifierFinDeTour();
        }

        if (session.Heros.EstVivant)
        {
            _ui.Pause();
            session.TransitionnerVers(_etats.TourJoueur);
        }
        else
        {
            session.TransitionnerVers(_etats.Defaite);
        }
    }

    public void Sortir(CombatSession session) { }

    private IIaStrategy IaPour(TypeEnnemi type)
    {
        if (!_iaParType.TryGetValue(type, out var ia))
            throw new InvalidOperationException($"Aucune IA configurée pour {type}.");
        return ia;
    }
}
