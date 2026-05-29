namespace CombatTourParTour.Domain.Events;

// Émis quand tous les ennemis d'une vague sont vaincus

public sealed class VagueTermineeEvent : EvenementCombat
{
    public int NumeroVague { get; }
    public int TotalVagues { get; }

    public VagueTermineeEvent(int numeroVague, int totalVagues)
    {
        if (numeroVague < 1)
            throw new ArgumentOutOfRangeException(nameof(numeroVague), "Le numéro de vague doit être >= 1.");
        if (totalVagues < numeroVague)
            throw new ArgumentOutOfRangeException(nameof(totalVagues), "Le total ne peut pas être inférieur au numéro courant.");

        NumeroVague = numeroVague;
        TotalVagues = totalVagues;
    }

    public override string Resume() => $"Vague {NumeroVague}/{TotalVagues} terminée !";
}
