using CombatTourParTour.Domain.Entites;

namespace CombatTourParTour.Application.Actions;

// Interface pour les actions de combat (Attaque, Compétence, Soin) des personnages

public interface ICombatAction
{
    string Nom { get; }

    // Pour les soins, refactoring ?
    bool CibleEstSoi { get; }

    bool PeutExecuter(IPersonnage executant, IPersonnage cible);

    void Executer(IPersonnage executant, IPersonnage cible);
}
