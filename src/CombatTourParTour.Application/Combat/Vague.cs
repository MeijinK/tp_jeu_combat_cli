using CombatTourParTour.Domain.Entites;

namespace CombatTourParTour.Application.Combat;

// Classe pour représenter une vague d'ennemis dans le combat

public sealed class Vague
{
    public int Numero { get; }
    private readonly List<Ennemi> _ennemis;

    public IReadOnlyList<Ennemi> Ennemis => _ennemis;

    public bool EstTerminee => _ennemis.All(e => !e.EstVivant);

    public IEnumerable<Ennemi> EnnemisVivants => _ennemis.Where(e => e.EstVivant); // filtrer les ennemis vivants

    public Vague(int numero, IEnumerable<Ennemi> ennemis)
    {
        if (numero < 1)
            throw new ArgumentOutOfRangeException(nameof(numero), "Le numéro de vague doit être >= 1.");
        if (ennemis is null)
            throw new ArgumentNullException(nameof(ennemis));

        Numero = numero;
        _ennemis = ennemis.ToList();

        if (_ennemis.Count == 0)
            throw new ArgumentException("Une vague doit contenir au moins un ennemi.", nameof(ennemis));
    }
}
