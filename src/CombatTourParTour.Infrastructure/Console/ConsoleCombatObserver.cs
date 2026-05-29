using CombatTourParTour.Application.Observers;
using CombatTourParTour.Domain.Events;
using SystemConsole = System.Console;

namespace CombatTourParTour.Infrastructure.Console;

public sealed class ConsoleCombatObserver : ICombatObserver
{
    public void SurEvenement(EvenementCombat evenement)
    {
        if (evenement is null)
            throw new ArgumentNullException(nameof(evenement));

        var couleurOriginale = SystemConsole.ForegroundColor;
        try
        {
            SystemConsole.ForegroundColor = CouleurPour(evenement);
            SystemConsole.WriteLine($"  > {evenement.Resume()}");
        }
        finally
        {
            SystemConsole.ForegroundColor = couleurOriginale;
        }
    }

    private static ConsoleColor CouleurPour(EvenementCombat evenement) => evenement switch
    {
        DegatsInfligesEvent { EstCritique: true } => ConsoleColor.Magenta,
        DegatsInfligesEvent                       => ConsoleColor.Red,
        PersonnageSoigneEvent                     => ConsoleColor.Green,
        PersonnageVaincuEvent                     => ConsoleColor.DarkGray,
        VagueTermineeEvent                        => ConsoleColor.Yellow,
        _                                          => ConsoleColor.Gray
    };
}
