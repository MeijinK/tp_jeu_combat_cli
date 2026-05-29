using CombatTourParTour.Application.Combat;

namespace CombatTourParTour.Application.Etats;

public interface IEtatCombat
{
    string Nom { get; }                       // debug
    void Entrer(CombatSession session);
    void Executer(CombatSession session);
    void Sortir(CombatSession session);
}
