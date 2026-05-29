using CombatTourParTour.Domain.Entites;
using CombatTourParTour.Domain.Enums;
using CombatTourParTour.Domain.ValueObjects;

namespace CombatTourParTour.Application.Factories;

public sealed class EnnemiFactory : IEnnemiFactory
{
    public const int GOBELIN_PV = 40;
    public const int GOBELIN_ATK = 8;
    public const int GOBELIN_ARMURE = 0;

    public const int ARCHER_PV = 35;
    public const int ARCHER_ATK = 12;
    public const int ARCHER_ARMURE = 5;

    public const int SQUELETTE_PV = 50;
    public const int SQUELETTE_ATK = 10;
    public const int SQUELETTE_ARMURE = 20;

    public const int BOSS_PV = 120;
    public const int BOSS_ATK = 16;
    public const int BOSS_ARMURE = 25;

    private readonly Dictionary<TypeEnnemi, Func<Ennemi>> _recettes;

    public EnnemiFactory()
    {
        _recettes = new Dictionary<TypeEnnemi, Func<Ennemi>>
        {
            [TypeEnnemi.Gobelin] = () => new Ennemi(
                "Gobelin",
                TypeEnnemi.Gobelin,
                new PointsDeVie(GOBELIN_PV, GOBELIN_PV),
                GOBELIN_ATK,
                GOBELIN_ARMURE),

            [TypeEnnemi.GobelinArcher] = () => new Ennemi(
                "Gobelin Archer",
                TypeEnnemi.GobelinArcher,
                new PointsDeVie(ARCHER_PV, ARCHER_PV),
                ARCHER_ATK,
                ARCHER_ARMURE),

            [TypeEnnemi.Squelette] = () => new Ennemi(
                "Squelette",
                TypeEnnemi.Squelette,
                new PointsDeVie(SQUELETTE_PV, SQUELETTE_PV),
                SQUELETTE_ATK,
                SQUELETTE_ARMURE),

            [TypeEnnemi.OrcBerserker] = () => new Ennemi(
                "Orc Berserker",
                TypeEnnemi.OrcBerserker,
                new PointsDeVie(BOSS_PV, BOSS_PV),
                BOSS_ATK,
                BOSS_ARMURE),
        };
    }

    public Ennemi Creer(TypeEnnemi type)
    {
        if (!_recettes.TryGetValue(type, out var recette))
            throw new ArgumentException($"Type d'ennemi inconnu : {type}", nameof(type));

        return recette();
    }
}
