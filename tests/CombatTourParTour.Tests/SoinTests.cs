using CombatTourParTour.Application.Actions;
using CombatTourParTour.Application.Observers;
using CombatTourParTour.Domain.Entites;
using CombatTourParTour.Domain.Enums;
using CombatTourParTour.Domain.ValueObjects;
using Xunit;

namespace CombatTourParTour.Tests;

public class SoinTests
{
    [Fact]
    public void Soin_CapeAuxPvMax()
    {
        // 70/80 + soin de 25 -> doit s'arrêter à 80, pas 95
        var soin = new SoinAction(new CombatEventPublisher());
        var heros = new Heros(
            "Test",
            ClasseHeros.Mage,
            new PointsDeVie(70, 80),
            force: 12,
            armure: 10,
            cdInitial: new Cooldown(0),
            soinsMax: 2);

        soin.Executer(heros, heros);

        Assert.Equal(80, heros.PointsDeVie.Actuels);
    }
}
