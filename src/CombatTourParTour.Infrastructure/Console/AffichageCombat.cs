using CombatTourParTour.Application.Combat;
using CombatTourParTour.Domain.Entites;
using CombatTourParTour.Domain.Events;
using SystemConsole = System.Console;

namespace CombatTourParTour.Infrastructure.Console;

public sealed class AffichageCombat
{
    private const string SEPARATEUR = "══════════════════════════════════════════";

    public void AfficherEtatCombat(CombatSession session)
    {
        EffacerEcran();
        SystemConsole.WriteLine(SEPARATEUR);
        SystemConsole.WriteLine($"  VAGUE {session.VagueCourante.Numero}/{session.Vagues.Count} — Tour du joueur");
        SystemConsole.WriteLine(SEPARATEUR);
        SystemConsole.WriteLine();

        AfficherStatsHeros(session.HerosBase);
        SystemConsole.WriteLine();
        AfficherListeEnnemis(session.VagueCourante.EnnemisVivants.ToList());
        SystemConsole.WriteLine();
    }

    public void AfficherMenu(IReadOnlyList<string> actionsLabels)
    {
        SystemConsole.WriteLine("  Actions :");
        for (int i = 0; i < actionsLabels.Count; i++)
            SystemConsole.WriteLine($"    {i + 1}. {actionsLabels[i]}");
    }

    public void AfficherFinDePartie(bool victoire)
    {
        SystemConsole.WriteLine();
        SystemConsole.WriteLine(SEPARATEUR);

        var couleurOrig = SystemConsole.ForegroundColor;
        SystemConsole.ForegroundColor = victoire ? ConsoleColor.Green : ConsoleColor.Red;
        SystemConsole.WriteLine(victoire ? "                 VICTOIRE !" : "                  DÉFAITE");
        SystemConsole.ForegroundColor = couleurOrig;

        SystemConsole.WriteLine(SEPARATEUR);
        SystemConsole.WriteLine();
    }

    public void AfficherJournal(IEnumerable<EvenementCombat> derniers)
    {
        EffacerEcran();
        SystemConsole.WriteLine(SEPARATEUR);
        SystemConsole.WriteLine("  JOURNAL DE COMBAT (derniers événements)");
        SystemConsole.WriteLine(SEPARATEUR);
        SystemConsole.WriteLine();

        var liste = derniers.ToList();
        if (liste.Count == 0)
        {
            SystemConsole.WriteLine("  (aucun événement)");
        }
        else
        {
            foreach (var evt in liste)
                SystemConsole.WriteLine($"  - {evt.Resume()}");
        }
        SystemConsole.WriteLine();
    }

    public void AfficherEntreVagues(int prochaineVague, int totalVagues)
    {
        SystemConsole.WriteLine();
        SystemConsole.WriteLine(SEPARATEUR);
        SystemConsole.WriteLine($"  VAGUE {prochaineVague}/{totalVagues} approche !");
        SystemConsole.WriteLine(SEPARATEUR);
    }


    private static void AfficherStatsHeros(Heros heros)
    {
        SystemConsole.WriteLine($"  Héros : {heros.Nom} ({heros.Classe})     PV : {heros.PointsDeVie.Actuels}/{heros.PointsDeVie.Maximum}");
        SystemConsole.WriteLine($"  Cooldown compétence : {heros.CooldownCompetence.Restant} tour(s)");
        SystemConsole.WriteLine($"  Soins restants : {heros.SoinsRestants}");
    }

    private static void AfficherListeEnnemis(IReadOnlyList<Ennemi> ennemis)
    {
        SystemConsole.WriteLine("  Ennemis :");
        for (int i = 0; i < ennemis.Count; i++)
        {
            var e = ennemis[i];
            SystemConsole.WriteLine($"    [{i + 1}] {e.Nom,-18} PV : {e.PointsDeVie.Actuels}/{e.PointsDeVie.Maximum}");
        }
    }

    private static void EffacerEcran()
    {
        try { SystemConsole.Clear(); } catch {}
    }
}
