using CombatTourParTour.Application.Services;
using CombatTourParTour.Domain.Entites;
using CombatTourParTour.Domain.Enums;
using CombatTourParTour.Domain.ValueObjects;
using Xunit;

namespace CombatTourParTour.Tests;

public class DegatsTests
{
    [Fact]
    public void AttaquePhysique_AppliqueArmure()
    {
        // Armure 50%, 20 dégâts physiques -> 20 × (1 − 0.5) = 10
        var calc = new CalculateurDegats();
        var cible = new Ennemi("Test", TypeEnnemi.Gobelin, new PointsDeVie(100, 100), 0, 50);
        var degats = new Degats(20, TypeDegats.Physique);

        var resultat = calc.Calculer(degats, cible);

        Assert.Equal(10, resultat);
    }
}
