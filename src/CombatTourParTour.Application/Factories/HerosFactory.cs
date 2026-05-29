using CombatTourParTour.Domain.Entites;
using CombatTourParTour.Domain.Enums;
using CombatTourParTour.Domain.ValueObjects;

namespace CombatTourParTour.Application.Factories;

public sealed class HerosFactory : IHerosFactory
{
    public const int GUERRIER_PV = 120;
    public const int GUERRIER_ATK = 18;
    public const int GUERRIER_ARMURE = 30;

    public const int MAGE_PV = 80;
    public const int MAGE_ATK = 12;
    public const int MAGE_ARMURE = 10;

    public const int VOLEUR_PV = 90;
    public const int VOLEUR_ATK = 14;
    public const int VOLEUR_ARMURE = 15;

    public const int SOINS_PAR_COMBAT = 2;
    public const int COOLDOWN_INITIAL = 0;

    private readonly Dictionary<ClasseHeros, Func<string, Heros>> _recettes;

    public HerosFactory()
    {
        _recettes = new Dictionary<ClasseHeros, Func<string, Heros>>
        {
            [ClasseHeros.Guerrier] = nom => new Heros(
                nom,
                ClasseHeros.Guerrier,
                new PointsDeVie(GUERRIER_PV, GUERRIER_PV),
                GUERRIER_ATK,
                GUERRIER_ARMURE,
                new Cooldown(COOLDOWN_INITIAL),
                SOINS_PAR_COMBAT),

            [ClasseHeros.Mage] = nom => new Heros(
                nom,
                ClasseHeros.Mage,
                new PointsDeVie(MAGE_PV, MAGE_PV),
                MAGE_ATK,
                MAGE_ARMURE,
                new Cooldown(COOLDOWN_INITIAL),
                SOINS_PAR_COMBAT),

            [ClasseHeros.Voleur] = nom => new Heros(
                nom,
                ClasseHeros.Voleur,
                new PointsDeVie(VOLEUR_PV, VOLEUR_PV),
                VOLEUR_ATK,
                VOLEUR_ARMURE,
                new Cooldown(COOLDOWN_INITIAL),
                SOINS_PAR_COMBAT),
        };
    }

    public Heros Creer(string nom, ClasseHeros classe)
    {
        if (string.IsNullOrWhiteSpace(nom))
            throw new ArgumentException("Le nom du héros ne peut pas être vide.", nameof(nom));
        if (!_recettes.TryGetValue(classe, out var recette))
            throw new ArgumentException($"Classe de héros inconnue : {classe}", nameof(classe));

        return recette(nom);
    }
}
