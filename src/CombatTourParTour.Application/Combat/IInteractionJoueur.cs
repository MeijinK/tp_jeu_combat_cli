using CombatTourParTour.Application.Actions;
using CombatTourParTour.Domain.Entites;
using CombatTourParTour.Domain.Events;

namespace CombatTourParTour.Application.Combat;

// Classe pour l'interface d'interaction avec le joueur pendant le combat

public interface IInteractionJoueur
{
    void AfficherEtatCombat(CombatSession session);

    ICombatAction? DemanderAction(IReadOnlyList<ICombatAction> actionsDisponibles);

    Ennemi DemanderCible(IReadOnlyList<Ennemi> ennemisVivants);

    void AfficherJournal(IReadOnlyList<EvenementCombat> derniers);

    void AfficherFinDePartie(bool victoire);

    void AfficherEntreVagues(int prochaineVague, int totalVagues);

    void Pause();
}
