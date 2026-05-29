using CombatTourParTour.Application.Observers;
using CombatTourParTour.Application.Services;
using CombatTourParTour.Domain.Entites;
using CombatTourParTour.Domain.Events;
using CombatTourParTour.Domain.ValueObjects;

namespace CombatTourParTour.Application.Actions;

// Classe pour l'attaque spéciale du Mage : Éclair. Dégâts magiques fixes (25), ignore 50% de l'armure, cooldown 3 tours.

public sealed class EclairAction : ICombatAction
{
    public const int DEGATS_FIXES = 25;
    public const int COOLDOWN = 3;

    private readonly CalculateurDegats _calculateur;
    private readonly CombatEventPublisher _publisher;

    public string Nom => "Éclair";
    public bool CibleEstSoi => false;

    public EclairAction(CalculateurDegats calculateur, CombatEventPublisher publisher)
    {
        _calculateur = calculateur;
        _publisher = publisher;
    }

    public bool PeutExecuter(IPersonnage executant, IPersonnage cible)
        => executant is Heros heros
           && heros.EstVivant
           && cible is not null && cible.EstVivant
           && heros.CooldownCompetence.EstPret;

    public void Executer(IPersonnage executant, IPersonnage cible)
    {
        if (!PeutExecuter(executant, cible))
            throw new InvalidOperationException("Éclair indisponible (cooldown actif ou KO).");

        var heros = (Heros)executant;
        var degats = new Degats(DEGATS_FIXES, TypeDegats.Magique);
        var montantFinal = _calculateur.Calculer(degats, cible);

        cible.SubirDegats(montantFinal);
        _publisher.Publier(new DegatsInfligesEvent(heros, cible, montantFinal));

        if (!cible.EstVivant)
            _publisher.Publier(new PersonnageVaincuEvent(cible));

        heros.DeclencherCooldown(COOLDOWN);
    }
}
