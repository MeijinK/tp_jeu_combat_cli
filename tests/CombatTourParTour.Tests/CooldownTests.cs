using CombatTourParTour.Application.Actions;
using CombatTourParTour.Application.Observers;
using CombatTourParTour.Application.Services;
using CombatTourParTour.Domain.Entites;
using CombatTourParTour.Domain.Enums;
using CombatTourParTour.Domain.ValueObjects;
using Xunit;

namespace CombatTourParTour.Tests;

public class CooldownTests
{
    [Fact]
    public void CompetenceBloquee_QuandCooldownActif()
    {
        // Guerrier avec cooldown = 1 -> FrappeLourde ne doit PAS pouvoir s'exécuter
        var frappe = new FrappeLourdeAction(new CalculateurDegats(), new CombatEventPublisher());
        var guerrier = new Heros(
            "Test",
            ClasseHeros.Guerrier,
            new PointsDeVie(120, 120),
            force: 18,
            armure: 30,
            cdInitial: new Cooldown(1),
            soinsMax: 2);
        var cible = new Ennemi("Cible", TypeEnnemi.Gobelin, new PointsDeVie(40, 40), 8, 0);

        Assert.False(frappe.PeutExecuter(guerrier, cible));
    }
}
