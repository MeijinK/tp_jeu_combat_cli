namespace CombatTourParTour.Application.Etats;

public sealed class EtatsRegistry
{
    public IEtatCombat TourJoueur { get; set; } = null!;
    public IEtatCombat TourEnnemi { get; set; } = null!;
    public IEtatCombat EntreVagues { get; set; } = null!;
    public IEtatCombat Victoire { get; set; } = null!;
    public IEtatCombat Defaite { get; set; } = null!;
}
