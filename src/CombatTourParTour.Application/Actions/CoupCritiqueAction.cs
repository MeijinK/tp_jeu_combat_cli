using CombatTourParTour.Application.Observers;
using CombatTourParTour.Application.Services;
using CombatTourParTour.Domain.Entites;
using CombatTourParTour.Domain.Events;
using CombatTourParTour.Domain.ValueObjects;

namespace CombatTourParTour.Application.Actions;

// Classe pour tenter de faire un coup critique : 30% de chance de doubler les dégâts, sinon dégâts normaux. Cooldown 2 tours.

public sealed class CoupCritiqueAction : ICombatAction
{
    public const double CHANCE_CRITIQUE = 0.30;
    public const int MULTIPLICATEUR_CRITIQUE = 2;
    public const int COOLDOWN = 2;

    private readonly CalculateurDegats _calculateur;
    private readonly CombatEventPublisher _publisher;
    private readonly Random _rng;

    public string Nom => "Coup Critique";
    public bool CibleEstSoi => false;

    public CoupCritiqueAction(CalculateurDegats calculateur, CombatEventPublisher publisher, Random rng)
    {
        _calculateur = calculateur;
        _publisher = publisher;
        _rng = rng;
    }

    public bool PeutExecuter(IPersonnage executant, IPersonnage cible)
        => executant is Heros heros
           && heros.EstVivant
           && cible is not null && cible.EstVivant
           && heros.CooldownCompetence.EstPret;

    // Tirage _rng.NextDouble() < 0.30 ; si oui, multiplie par 2 et publie
    // l'event avec estCritique = true.
    public void Executer(IPersonnage executant, IPersonnage cible)
    {
        if (!PeutExecuter(executant, cible))
            throw new InvalidOperationException("Coup Critique indisponible (cooldown actif ou KO).");

        var heros = (Heros)executant;
        var estCritique = _rng.NextDouble() < CHANCE_CRITIQUE;

        var degats = new Degats(heros.Force, TypeDegats.Physique);
        var montantFinal = _calculateur.Calculer(degats, cible, estCritique);

        cible.SubirDegats(montantFinal);
        _publisher.Publier(new DegatsInfligesEvent(heros, cible, montantFinal, estCritique));

        if (!cible.EstVivant)
            _publisher.Publier(new PersonnageVaincuEvent(cible));

        heros.DeclencherCooldown(COOLDOWN);
    }
}
