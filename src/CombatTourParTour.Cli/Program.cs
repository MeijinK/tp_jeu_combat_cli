using System.Text;
using CombatTourParTour.Application.Actions;
using CombatTourParTour.Application.Combat;
using CombatTourParTour.Application.Etats;
using CombatTourParTour.Application.Factories;
using CombatTourParTour.Application.Ia;
using CombatTourParTour.Application.Observers;
using CombatTourParTour.Application.Services;
using CombatTourParTour.Domain.Enums;
using CombatTourParTour.Infrastructure.Console;

System.Console.OutputEncoding = Encoding.UTF8;
System.Console.InputEncoding = Encoding.UTF8;

// infra
var saisie = new SaisieConsole();
var affichage = new AffichageCombat();
var menuConsole = new MenuConsole(saisie);
var interaction = new InteractionJoueurConsole(affichage, saisie);

// observers
var publisher = new CombatEventPublisher();
var journal = new JournalObserver();
var consoleObserver = new ConsoleCombatObserver();
publisher.Abonner(journal);
publisher.Abonner(consoleObserver);

// Calculs
var calculateur = new CalculateurDegats();
var rng = new Random();

// actions de base
var attaqueBasique = new AttaqueBasiqueAction(calculateur, publisher);
var frappeLourde = new FrappeLourdeAction(calculateur, publisher);
var eclair = new EclairAction(calculateur, publisher);
var coupCritique = new CoupCritiqueAction(calculateur, publisher, rng);
var soin = new SoinAction(publisher);

// factories
var herosFactory = new HerosFactory();
var ennemiFactory = new EnnemiFactory();

// enregistrement du héros
var (nom, classe) = menuConsole.DemanderCreationHeros();
var heros = herosFactory.Creer(nom, classe);

// initialisationn actions par classe
var actionsHero = classe switch
{
    ClasseHeros.Guerrier => new ICombatAction[] { attaqueBasique, frappeLourde, soin },
    ClasseHeros.Mage     => new ICombatAction[] { attaqueBasique, eclair, soin },
    ClasseHeros.Voleur   => new ICombatAction[] { attaqueBasique, coupCritique, soin },
    _ => throw new InvalidOperationException("Classe inconnue.")
};

// vagues
var vagues = new List<Vague>
{
    new(1, new[]
    {
        ennemiFactory.Creer(TypeEnnemi.Gobelin)
    }),
    new(2, new[]
    {
        ennemiFactory.Creer(TypeEnnemi.GobelinArcher),
        ennemiFactory.Creer(TypeEnnemi.Squelette)
    }),
    new(3, new[]
    {
        ennemiFactory.Creer(TypeEnnemi.OrcBerserker)
    }),
};

// ias
var iaParType = new Dictionary<TypeEnnemi, IIaStrategy>
{
    [TypeEnnemi.Gobelin]       = new AttaqueSimpleIa(attaqueBasique),
    [TypeEnnemi.GobelinArcher] = new AttaqueSimpleIa(attaqueBasique),
    [TypeEnnemi.Squelette]     = new AttaqueSimpleIa(attaqueBasique),
    [TypeEnnemi.OrcBerserker]  = new AttaqueSimpleIa(attaqueBasique),
};

// etats du cobat
var etats = new EtatsRegistry();
etats.TourJoueur  = new TourJoueurState(interaction, actionsHero, journal, etats);
etats.TourEnnemi  = new TourEnnemiState(interaction, iaParType, etats);
etats.EntreVagues = new EntreVaguesState(interaction, etats);
etats.Victoire    = new VictoireState(interaction);
etats.Defaite     = new DefaiteState(interaction);

// démarrage de la partie
var session = new CombatSession(heros, vagues, publisher, etats.TourJoueur);
session.Demarrer();

while (!session.EstTerminee)
{
    session.Avancer();
}

saisie.AttendreEntree();
