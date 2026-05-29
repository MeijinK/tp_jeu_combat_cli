using CombatTourParTour.Application.Observers;
using CombatTourParTour.Application.Services;
using CombatTourParTour.Domain.Entites;
using CombatTourParTour.Domain.Events;
using CombatTourParTour.Domain.ValueObjects;

namespace CombatTourParTour.Application.Actions;

// Classe pour la compétence spéciale du Guerrier : Frappe Lourde. Dégâts physiques = Force × 1.5, cooldown 2 tours.

public sealed class FrappeLourdeAction : ICombatAction
{
    public const double MULTIPLICATEUR = 1.5;
    public const int COOLDOWN = 2;

    private readonly CalculateurDegats _calculateur;
    private readonly CombatEventPublisher _publisher;

    public string Nom => "Frappe Lourde";
    public bool CibleEstSoi => false;

    public FrappeLourdeAction(CalculateurDegats calculateur, CombatEventPublisher publisher)
    {
        _calculateur = calculateur;
        _publisher = publisher;
    }

    public bool PeutExecuter(IPersonnage executant, IPersonnage cible)
        => executant is Heros heros
           && heros.EstVivant
           && cible is not null && cible.EstVivant
           && heros.CooldownCompetence.EstPret;

    // Inflige dégâts × 1.5 puis appelle heros.DeclencherCooldown(2).
    public void Executer(IPersonnage executant, IPersonnage cible)
    {
        if (!PeutExecuter(executant, cible))
            throw new InvalidOperationException("Frappe Lourde indisponible (cooldown actif ou KO).");

        var heros = (Heros)executant;
        var montantBrut = (int)Math.Round(heros.Force * MULTIPLICATEUR, MidpointRounding.AwayFromZero);
        var degats = new Degats(montantBrut, TypeDegats.Physique);
        var montantFinal = _calculateur.Calculer(degats, cible);

        cible.SubirDegats(montantFinal);
        _publisher.Publier(new DegatsInfligesEvent(heros, cible, montantFinal));

        if (!cible.EstVivant)
            _publisher.Publier(new PersonnageVaincuEvent(cible));

        heros.DeclencherCooldown(COOLDOWN);
    }
}
