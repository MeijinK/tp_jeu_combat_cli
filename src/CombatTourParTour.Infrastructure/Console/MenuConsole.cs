using CombatTourParTour.Application.Factories;
using CombatTourParTour.Domain.Enums;
using SystemConsole = System.Console;

namespace CombatTourParTour.Infrastructure.Console;

public sealed class MenuConsole
{
    private readonly SaisieConsole _saisie;

    public MenuConsole(SaisieConsole saisie)
    {
        _saisie = saisie ?? throw new ArgumentNullException(nameof(saisie));
    }

    public (string Nom, ClasseHeros Classe) DemanderCreationHeros()
    {
        try { SystemConsole.Clear(); } catch { /* non-tty */ }

        SystemConsole.WriteLine("╔══════════════════════════════════════════╗");
        SystemConsole.WriteLine("║        COMBAT TOUR PAR TOUR              ║");
        SystemConsole.WriteLine("╚══════════════════════════════════════════╝");
        SystemConsole.WriteLine();

        var nom = _saisie.LireNomNonVide("  Nom du héros : ");
        SystemConsole.WriteLine();

        SystemConsole.WriteLine("  Choisissez votre classe :");
        SystemConsole.WriteLine($"    1. Guerrier ({HerosFactory.GUERRIER_PV} PV, {HerosFactory.GUERRIER_ATK} ATK, {HerosFactory.GUERRIER_ARMURE}% armure) — Frappe Lourde (×1.5, CD 2)");
        SystemConsole.WriteLine($"    2. Mage     ({HerosFactory.MAGE_PV} PV, {HerosFactory.MAGE_ATK} ATK, {HerosFactory.MAGE_ARMURE}% armure) — Éclair (25 magique, ignore 50% armure, CD 3)");
        SystemConsole.WriteLine($"    3. Voleur   ({HerosFactory.VOLEUR_PV} PV, {HerosFactory.VOLEUR_ATK} ATK, {HerosFactory.VOLEUR_ARMURE}% armure) — Coup Critique (30% ×2, CD 2)");

        var choix = _saisie.LireEntierDansPlage("  Votre choix : ", 1, 3);
        var classe = choix switch
        {
            1 => ClasseHeros.Guerrier,
            2 => ClasseHeros.Mage,
            3 => ClasseHeros.Voleur,
            _ => throw new InvalidOperationException("Branche inatteignable.")
        };

        return (nom, classe);
    }
}
