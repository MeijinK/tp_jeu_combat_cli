using SystemConsole = System.Console;

namespace CombatTourParTour.Infrastructure.Console;

public sealed class SaisieConsole
{
    public string LireNomNonVide(string question)
    {
        while (true)
        {
            SystemConsole.Write(question);
            var ligne = SystemConsole.ReadLine();
            if (!string.IsNullOrWhiteSpace(ligne))
                return ligne.Trim();

            SystemConsole.WriteLine("  Saisie invalide : le nom ne peut pas être vide.");
        }
    }

    public int LireEntierDansPlage(string question, int min, int max)
    {
        if (min > max)
            throw new ArgumentException("min doit être <= max.", nameof(min));

        while (true)
        {
            SystemConsole.Write(question);
            var ligne = SystemConsole.ReadLine();
            if (int.TryParse(ligne, out var n) && n >= min && n <= max)
                return n;

            SystemConsole.WriteLine($"  Saisie invalide : entrez un nombre entre {min} et {max}.");
        }
    }

    public void AttendreEntree()
    {
        SystemConsole.Write("  Appuyez sur Entrée pour continuer...");
        SystemConsole.ReadLine();
    }
}
