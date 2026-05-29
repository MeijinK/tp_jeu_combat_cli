using CombatTourParTour.Application.Etats;
using CombatTourParTour.Application.Observers;
using CombatTourParTour.Domain.Entites;

namespace CombatTourParTour.Application.Combat;

// Classe pour gérer une session de combat : état complet d'une partie en cours

public sealed class CombatSession
{
    public IPersonnage Heros { get; set; }

    // Permettre à l'UI
    // d'accéder à Classe / Cooldown / SoinsRestants même quand le héros est
    // wrappé. Les décorateurs délèguent SubirDegats/Soigner à l'instance
    // interne, donc HerosBase.PointsDeVie reflète toujours l'état courant
    public Heros HerosBase { get; }

    public IReadOnlyList<Vague> Vagues { get; }
    public int IndexVagueCourante { get; private set; }
    public Vague VagueCourante => Vagues[IndexVagueCourante];

    public CombatEventPublisher Publisher { get; }

    private IEtatCombat _etatCourant;

    public bool EstTerminee { get; private set; }
    public bool VictoireFinale { get; private set; }

    public CombatSession(Heros heros, IReadOnlyList<Vague> vagues, CombatEventPublisher publisher, IEtatCombat etatInitial)
    {
        if (heros is null) throw new ArgumentNullException(nameof(heros));
        if (vagues is null) throw new ArgumentNullException(nameof(vagues));
        if (vagues.Count == 0) throw new ArgumentException("Au moins une vague est requise.", nameof(vagues));
        if (publisher is null) throw new ArgumentNullException(nameof(publisher));
        if (etatInitial is null) throw new ArgumentNullException(nameof(etatInitial));

        HerosBase = heros;
        Heros = heros;
        Vagues = vagues;
        IndexVagueCourante = 0;
        Publisher = publisher;
        _etatCourant = etatInitial;
    }

    public void Demarrer()
    {
        _etatCourant.Entrer(this);
    }

    public void Avancer()
    {
        if (EstTerminee)
            return;
        _etatCourant.Executer(this);
    }

    public void TransitionnerVers(IEtatCombat nouvelEtat)
    {
        if (nouvelEtat is null)
            throw new ArgumentNullException(nameof(nouvelEtat));

        _etatCourant.Sortir(this);
        _etatCourant = nouvelEtat;
        _etatCourant.Entrer(this);
    }

    public void AvancerVague()
    {
        if (EstDerniereVague)
            throw new InvalidOperationException("Aucune vague suivante.");

        IndexVagueCourante++;
    }

    public void Terminer(bool victoire)
    {
        EstTerminee = true;
        VictoireFinale = victoire;
    }

    public bool EstDerniereVague => IndexVagueCourante == Vagues.Count - 1;
}
