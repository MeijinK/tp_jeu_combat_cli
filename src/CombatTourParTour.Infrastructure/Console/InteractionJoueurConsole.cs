using CombatTourParTour.Application.Actions;
using CombatTourParTour.Application.Combat;
using CombatTourParTour.Domain.Entites;
using CombatTourParTour.Domain.Events;
using SystemConsole = System.Console;

namespace CombatTourParTour.Infrastructure.Console;

public sealed class InteractionJoueurConsole : IInteractionJoueur
{
    private const string LABEL_JOURNAL = "Journal";

    private readonly AffichageCombat _affichage;
    private readonly SaisieConsole _saisie;

    public InteractionJoueurConsole(AffichageCombat affichage, SaisieConsole saisie)
    {
        _affichage = affichage ?? throw new ArgumentNullException(nameof(affichage));
        _saisie = saisie ?? throw new ArgumentNullException(nameof(saisie));
    }

    public void AfficherEtatCombat(CombatSession session)
        => _affichage.AfficherEtatCombat(session);

    public ICombatAction? DemanderAction(IReadOnlyList<ICombatAction> actionsDisponibles)
    {
        if (actionsDisponibles is null || actionsDisponibles.Count == 0)
            throw new ArgumentException("Au moins une action doit être disponible.", nameof(actionsDisponibles));

        // actions filtrées + "Journal" en dernier.
        var labels = actionsDisponibles.Select(a => a.Nom).Append(LABEL_JOURNAL).ToList();
        _affichage.AfficherMenu(labels);

        var choix = _saisie.LireEntierDansPlage("  Votre choix : ", 1, labels.Count);

        // "Journal" → null = signal pour l'appelant.
        return choix == labels.Count ? null : actionsDisponibles[choix - 1];
    }

    public Ennemi DemanderCible(IReadOnlyList<Ennemi> ennemisVivants)
    {
        if (ennemisVivants is null || ennemisVivants.Count == 0)
            throw new ArgumentException("Au moins un ennemi vivant requis.", nameof(ennemisVivants));

        // Quand il n'y a qu'une cible
        if (ennemisVivants.Count == 1)
            return ennemisVivants[0];

        SystemConsole.WriteLine();
        SystemConsole.WriteLine("  Cible :");
        for (int i = 0; i < ennemisVivants.Count; i++)
            SystemConsole.WriteLine($"    [{i + 1}] {ennemisVivants[i].Nom}");

        var choix = _saisie.LireEntierDansPlage("  Votre choix : ", 1, ennemisVivants.Count);
        return ennemisVivants[choix - 1];
    }

    public void AfficherJournal(IReadOnlyList<EvenementCombat> derniers)
    {
        _affichage.AfficherJournal(derniers);
        _saisie.AttendreEntree();
    }

    public void AfficherFinDePartie(bool victoire)
        => _affichage.AfficherFinDePartie(victoire);

    public void AfficherEntreVagues(int prochaineVague, int totalVagues)
        => _affichage.AfficherEntreVagues(prochaineVague, totalVagues);

    public void Pause() => _saisie.AttendreEntree();
}
