using CombatTourParTour.Application.Observers;
using CombatTourParTour.Application.Services;
using CombatTourParTour.Domain.Entites;
using CombatTourParTour.Domain.Events;
using CombatTourParTour.Domain.ValueObjects;

namespace CombatTourParTour.Application.Actions;

// Classe de l'attaque de base, partagée par tous les personnages  

public sealed class AttaqueBasiqueAction : ICombatAction
{
    private readonly CalculateurDegats _calculateur;
    private readonly CombatEventPublisher _publisher;

    public string Nom => "Attaque de base";
    public bool CibleEstSoi => false;

    public AttaqueBasiqueAction(CalculateurDegats calculateur, CombatEventPublisher publisher)
    {
        _calculateur = calculateur;
        _publisher = publisher;
    }

    public bool PeutExecuter(IPersonnage executant, IPersonnage cible)
        => executant is not null && cible is not null && executant.EstVivant && cible.EstVivant;

    public void Executer(IPersonnage executant, IPersonnage cible)
    {
        if (!PeutExecuter(executant, cible))
            throw new InvalidOperationException("Attaque basique impossible (exécutant ou cible KO).");

        var degats = new Degats(executant.Force, TypeDegats.Physique);
        var montantFinal = _calculateur.Calculer(degats, cible);

        cible.SubirDegats(montantFinal);
        _publisher.Publier(new DegatsInfligesEvent(executant, cible, montantFinal));

        if (!cible.EstVivant)
            _publisher.Publier(new PersonnageVaincuEvent(cible));
    }
}
