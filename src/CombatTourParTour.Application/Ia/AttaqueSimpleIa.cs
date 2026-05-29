using CombatTourParTour.Application.Actions;
using CombatTourParTour.Domain.Entites;

namespace CombatTourParTour.Application.Ia;

public sealed class AttaqueSimpleIa : IIaStrategy
{
    private readonly ICombatAction _attaqueBasique;

    public AttaqueSimpleIa(ICombatAction attaqueBasique)
    {
        _attaqueBasique = attaqueBasique ?? throw new ArgumentNullException(nameof(attaqueBasique));
    }

    public ICombatAction ChoisirAction(IPersonnage executant, IPersonnage cible)
    {
        if (executant is null)
            throw new ArgumentNullException(nameof(executant));
        if (cible is null)
            throw new ArgumentNullException(nameof(cible));

        return _attaqueBasique;
    }
}
