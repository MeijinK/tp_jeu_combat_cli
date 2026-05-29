## Design patterns appliqués

| Pattern   | Interface et classes clés                                                                                                                                                                                  | Rôle dans le jeu                                                                                                                                                                                       |
|-----------|------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| Strategy  | `ICombatAction`, `AttaqueBasiqueAction`, `FrappeLourdeAction`, `EclairAction`, `CoupCritiqueAction`, `SoinAction`, `IIaStrategy`, `AttaqueSimpleIa`                                                         | Chaque action de combat est un algorithme interchangeable. Le menu et l'IA délèguent l'exécution à l'action choisie au lieu de calculer eux-mêmes les dégâts.                                          |
| State     | `IEtatCombat`, `TourJoueurState`, `TourEnnemiState`, `EntreVaguesState`, `VictoireState`, `DefaiteState`, `CombatSession`, `EtatsRegistry`                                                                  | Le déroulement du combat est piloté par une machine à états. Chaque phase est une classe distincte avec ses propres hooks `Entrer / Executer / Sortir`. Aucune cascade de `if/else` sur un enum.       |
| Factory   | `IHerosFactory`, `HerosFactory`, `IEnnemiFactory`, `EnnemiFactory`                                                                                                                                          | La création des personnages est centralisée dans un registre dictionnaire. Ajouter une classe de héros ou un type d'ennemi se fait sans modifier le code consommateur.                                 |
| Observer  | `ICombatObserver`, `CombatEventPublisher`, `JournalObserver`, `ConsoleCombatObserver`, `EvenementCombat` et ses dérivés (`DegatsInfligesEvent`, `PersonnageSoigneEvent`, `PersonnageVaincuEvent`, `VagueTermineeEvent`) | Les actions publient des événements via un bus. Le journal les mémorise, l'observer console les affiche en temps réel. Le domaine ne dépend pas de la console : un nouvel observer peut s'ajouter sans modifier le code existant. |

### Pourquoi Strategy

Les cinq actions de combat ont des comportements très différents les uns des autres : cooldowns variables, dégâts magiques fixes, multiplicateurs × 1,5 ou × 2, soin auto-ciblé, tirage aléatoire pour le critique. Les regrouper dans une seule classe imposerait un `switch` géant sur le type d'action. Avec Strategy, ajouter une nouvelle compétence se résume à créer une classe qui implémente `ICombatAction`, sans toucher au menu, à l'IA ou à la machine d'état. Le même contrat sert pour le joueur et pour l'IA ennemie (`IIaStrategy` retourne une `ICombatAction`), ce qui évite de maintenir deux systèmes parallèles.

### Pourquoi State

Le combat enchaîne cinq phases distinctes avec des transitions précises : le tour joueur peut mener à quatre états différents selon le résultat de l'action (tour ennemi, entre-vagues, victoire ou défaite). Avec State, chaque phase est isolée dans sa propre classe avec ses hooks `Entrer / Executer / Sortir`. Les transitions sont explicites (`session.TransitionnerVers(...)`) ce qui rend le flux du combat lisible et traçable.

### Pourquoi Factory

Un héros se construit avec sept paramètres (nom, classe, PV, force, armure, cooldown initial, charges de soin) ; un ennemi avec cinq. Sans Factory, ces `new` se retrouveraient dispersés dans `Program.cs` ou dans l'UI, avec les valeurs en dur dupliquées à chaque type. La Factory centralise toutes les stats dans des constantes nommées (`GUERRIER_PV`, `BOSS_ATK`, etc.). Le registre `Dictionary<type, fonction de création>` permet d'ajouter une nouvelle classe de héros ou un nouveau type d'ennemi par une simple entrée dans le dictionnaire, sans modifier la méthode `Creer`.

### Pourquoi Observer

Sans Observer, chaque action devrait écrire à la fois dans la console et dans une liste de journal, ce qui couplerait le domaine à `System.Console` et rendrait les tests impossibles sans mocker la console. Avec Observer, le domaine ne publie qu'un objet `EvenementCombat` immuable ; chaque observer décide ce qu'il en fait — `JournalObserver` mémorise pour la consultation différée, `ConsoleCombatObserver` affiche en temps réel avec couleurs. Ajouter un futur tracker de statistiques, un système de sons ou un export JSON revient à créer une classe `ICombatObserver` et l'abonner dans `Program.cs`, sans modifier aucune action existante.

## Structure des dossiers

```
CombatTourParTour.sln
+-- src/
|   +-- CombatTourParTour.Domain/
|   |   +-- Entites/         Personnage, Heros, Ennemi, IPersonnage
|   |   +-- ValueObjects/    PointsDeVie, Degats, Cooldown
|   |   +-- Enums/           ClasseHeros, TypeEnnemi
|   |   \-- Events/          EvenementCombat et ses derives
|   +-- CombatTourParTour.Application/
|   |   +-- Actions/         Strategy : ICombatAction + 5 implementations
|   |   +-- Etats/           State : IEtatCombat + 5 etats + EtatsRegistry
|   |   +-- Factories/       Factory : Heros et Ennemi
|   |   +-- Ia/              Strategy IA : IIaStrategy + AttaqueSimpleIa
|   |   +-- Observers/       Observer : ICombatObserver, Publisher, JournalObserver
|   |   +-- Services/        CalculateurDegats
|   |   \-- Combat/          CombatSession, Vague, IInteractionJoueur
|   +-- CombatTourParTour.Infrastructure/
|   |   \-- Console/         Saisie, Affichage, Menu, InteractionJoueurConsole, ConsoleCombatObserver
|   \-- CombatTourParTour.Cli/
|       \-- Program.cs       Composition root (cablage des dependances)
\-- tests/
    \-- CombatTourParTour.Tests/
        +-- DegatsTests.cs
        +-- SoinTests.cs
        \-- CooldownTests.cs
```

## Tests

```
dotnet test
```

Trois tests unitaires couvrent les règles principales du combat, sur la logique pure (sans console) :

- `AttaquePhysique_AppliqueArmure` : une attaque physique applique correctement le pourcentage d'armure de la cible.
- `Soin_CapeAuxPvMax` : un soin ne fait jamais dépasser le maximum de points de vie.
- `CompetenceBloquee_QuandCooldownActif` : une compétence dont le cooldown est encore actif ne peut pas s'exécuter.

Les nombres magiques sont remplacés par des constantes nommées dans chaque classe (`MULTIPLICATEUR`, `COOLDOWN`, `DEGATS_FIXES`, etc.). Les méthodes restent courtes et n'effectuent qu'une seule responsabilité.
