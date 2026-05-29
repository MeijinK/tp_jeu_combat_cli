using CombatTourParTour.Application.Actions;
using CombatTourParTour.Domain.Entites;

namespace CombatTourParTour.Application.Ia;

public interface IIaStrategy
{
    ICombatAction ChoisirAction(IPersonnage executant, IPersonnage cible);
}
