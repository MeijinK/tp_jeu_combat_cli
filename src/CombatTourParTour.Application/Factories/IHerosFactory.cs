using CombatTourParTour.Domain.Entites;
using CombatTourParTour.Domain.Enums;

namespace CombatTourParTour.Application.Factories;

public interface IHerosFactory
{
    Heros Creer(string nom, ClasseHeros classe);
}
