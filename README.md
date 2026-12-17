# 👽 Embervault

> Un RPG au tour par tour en C# et Blazor, réalisé en groupe pour mettre en pratique la programmation orientée objet.

---

## 📖 Concept du jeu

**Embervault** est une planète volcanique où des braises éternelles nourrissent des cristaux vivants, la source de vie du peuple alien qui l'habite.

Un jour, des vaisseaux humains se posent à sa surface. Leur but : extraire les cristaux et piller la planète. Le joueur incarne un guerrier alien qui doit repousser les envahisseurs. Il traverse **3 zones**, de la Forêt de cristal jusqu'à la Base humaine, et affronte le **Commandant** humain pour libérer Embervault.

Le jeu se joue au tour par tour, sur une carte en grille 2D vue du dessus, directement dans le navigateur grâce à une interface **Blazor**.

---

## 🎮 Règles et mécaniques principales

### Choix du héros

Au début de la partie, le joueur donne un nom à son héros et choisit sa classe :

| Classe | Style | Compétence spéciale |
|---|---|---|
| 🪨 **Grondak** | Colosse : beaucoup de PV, carapace épaisse | **Charge sismique** : inflige le double des dégâts |
| 🧠 **Mentharys** | Psionique : attaque élevée, mais fragile | **Onde mentale** : dégâts qui ignorent la défense, coûte de l'énergie |
| 🦎 **Nyxar** | Rôdeur : rapide et furtif | **Frappe furtive** : forte chance de coup critique (dégâts x3) |

Chaque héros a des **points de vie (PV)**, de l'**attaque**, de la **défense** et de l'**énergie**. L'énergie sert à lancer la compétence spéciale.

### Exploration

- Chaque zone est une grille de **10 × 10** cases.
- Le héros se déplace d'une case à la fois avec les **flèches du clavier**, les touches **ZQSD** ou les boutons à l'écran.
- Chaque pas rend un peu d'énergie.

| Case | Effet |
|---|---|
| 🟫 Sol | Case libre |
| 🧱 Mur | Infranchissable |
| 🚪 Porte | Verrouillée : il faut un **badge d'accès** dans l'inventaire |
| 🌀 Portail | Mène à la zone suivante |
| 📦 Caisse | Caisse de ravitaillement humaine : contient des éclats et un objet |
| 🪖🤖 Envahisseur | Marcher dessus déclenche un combat |

### Les 3 zones

1. **Forêt de cristal** : des soldats patrouillent entre les cristaux.
2. **Canyons de braise** : des drones de combat surveillent les canyons.
3. **Base humaine** : le Commandant se cache derrière une porte verrouillée.

### Combat

Un combat commence quand le héros arrive sur la case d'un envahisseur. À chaque tour, le joueur choisit une action :

1. **Attaquer** : dégâts = attaque du héros − défense de la cible (au minimum 1).
2. **Compétence** : la compétence spéciale de la classe (coûte de l'énergie).
3. **Objet** : utiliser un objet de l'inventaire, par exemple une potion.
4. **Fuir** : 50 % de chances de s'échapper et de revenir sur la case précédente.

L'envahisseur joue ensuite son tour. Le combat se termine quand l'un des deux tombe à 0 PV.

### Envahisseurs

| Envahisseur | Particularité |
|---|---|
| 🪖 **Soldat** | Faible, mais souvent en groupe. Peut laisser une potion en mourant. |
| 🤖 **Drone** | Blindé : il ne subit que la **moitié des dégâts physiques**. L'Onde mentale de Mentharys est très efficace contre lui. |
| 🦾 **Commandant** (boss) | Combat en **2 phases** : avec son exosquelette, il tire des missiles ; une fois en dessous de la moitié de ses PV, l'exosquelette est détruit et il attaque au pistolet. |

### Objets et trésors

| Objet | Effet |
|---|---|
| 🧪 **Potion** | Rend des PV ou de l'énergie. Disparaît après utilisation. |
| ⚡ **Arme** (ex. Griffes plasma) | Augmente l'attaque quand elle est équipée |
| 🛡️ **Armure** (ex. Carapace renforcée) | Augmente la défense quand elle est équipée |
| 💳 **Badge d'accès** | Ouvre les portes de la base humaine |
| 💎 **Éclats d'ember** | La monnaie du jeu, trouvée dans les caisses et sur les envahisseurs |

L'inventaire a une **capacité limitée**. Quand on équipe une nouvelle arme ou armure, l'ancienne retourne dans l'inventaire.

### Progression

- Chaque envahisseur vaincu rapporte de l'**XP** et des **éclats d'ember**.
- Il faut `niveau × 100` XP pour passer au niveau suivant. À chaque niveau, le héros gagne des PV, de l'attaque, de la défense et de l'énergie, et il est entièrement soigné.

### Victoire / Défaite

- 🏆 **Victoire** : le Commandant est vaincu, Embervault est libérée.
- ☠️ **Défaite** : les PV du héros tombent à 0.

---

## 🛠️ Documentation technique

### Architecture de la solution

La logique du jeu est **séparée** de l'interface graphique :

```
Embervault/
├── Embervault.sln
└── src/
    ├── Embervault.Core/                 # Bibliothèque de classes : toute la logique du jeu
    │   ├── Personnages/                 # 👤 Personne 1
    │   │   ├── Personnage.cs, Heros.cs, Envahisseur.cs, TypeDegat.cs
    │   │   ├── Grondak.cs, Mentharys.cs, Nyxar.cs
    │   │   └── Soldat.cs, Drone.cs, Commandant.cs
    │   ├── Objets/                      # 👤 Personne 2
    │   │   ├── Objet.cs, IUtilisable.cs, IEquipable.cs
    │   │   └── Potion.cs, Arme.cs, Armure.cs, BadgeAcces.cs
    │   ├── Monde/                       # 👤 Personne 3
    │   │   ├── Carte.cs, Case.cs, TypeCase.cs, Caisse.cs
    │   │   └── Fabrique.cs, Niveaux.cs  # plans texte des 3 zones
    │   └── Jeu/
    │       ├── Combat.cs                # 👤 Personne 1
    │       ├── Inventaire.cs            # 👤 Personne 2
    │       └── Partie.cs, Enums.cs      # 👤 Personne 3
    └── Embervault.Web/                  # 👤 Personne 4 : application Blazor
        ├── Program.cs
        ├── Services/ServicePartie.cs    # garde la partie en mémoire
        ├── Components/
        │   ├── App.razor, Routes.razor, _Imports.razor
        │   ├── Layout/MainLayout.razor
        │   ├── Pages/Accueil.razor      # choix du nom et du héros
        │   ├── Pages/PageJeu.razor      # carte, infos, journal
        │   └── Composants/              # CaseCarte, BarreDeVie, FicheHeros,
        │                                # ListeInventaire, PanneauCombat
        └── wwwroot/
            ├── app.css                  # style pixel art
            └── sprites/                 # images 16x16 (héros, ennemis, tuiles, objets)
```

Blazor ne contient **aucune règle du jeu** : il affiche l'état de la `Partie` et lui transmet les actions du joueur.

### Comment le code est organisé

Toutes les classes existent déjà, avec leurs propriétés, leurs constructeurs et la signature de leurs méthodes. Le code des méthodes reste à écrire : chacune contient un commentaire `// TODO (Personne X)` qui explique les étapes.

Pour retrouver toutes les tâches restantes :

```bash
grep -rn "TODO" src/
```

Dans Visual Studio, la fenêtre **Affichage → Liste des tâches** les affiche aussi.

Tant qu'une méthode n'est pas écrite, elle lance une `NotImplementedException`. Le jeu démarre et affiche déjà la carte, mais les déplacements et les combats ne fonctionnent qu'une fois les `TODO` remplis.

### Vue d'ensemble des classes

```
Personnage (abstract)
 ├── Heros (abstract)
 │    ├── Grondak     → compétence : Charge sismique (dégâts x2)
 │    ├── Mentharys   → compétence : Onde mentale (ignore la défense, coûte de l'énergie)
 │    └── Nyxar       → compétence : Frappe furtive (chance de coup critique x3)
 └── Envahisseur (abstract)
      ├── Soldat      → faible, souvent en groupe
      ├── Drone       → résiste aux attaques physiques (dégâts /2)
      └── Commandant  → boss, 2 phases (avec puis sans exosquelette)

Objet (abstract)
 ├── Potion (IUtilisable)            → soigne PV ou énergie
 ├── Arme (IEquipable)               → +attaque (ex. Griffes plasma)
 ├── Armure (IEquipable)             → +défense (ex. Carapace renforcée)
 └── BadgeAcces                      → ouvre une porte de la base humaine

Carte          → contient Case[,], construite à partir d'un plan texte
Case           → Type (Sol, Mur, Porte, Portail) + contenu éventuel
Caisse         → caisse de ravitaillement : éclats d'ember + liste d'Objet
Inventaire     → List<Objet>, capacité max
Combat         → gère les tours entre un Heros et un Envahisseur
Partie         → l'état global du jeu (héros, zone actuelle, position, journal)
```

### Diagramme de classes

```mermaid
classDiagram
    direction TB

    class Personnage {
        <<abstract>>
        +string Nom
        +int PointsDeVie «private set»
        +int PointsDeVieMax
        +int Attaque
        +int Defense
        +bool EstVivant
        +string Symbole*
        +RecevoirDegats(int degats, TypeDegat type) int
        +Soigner(int montant) void
        +Attaquer(Personnage cible) int
        #CalculerDegatsRecus(int degats, TypeDegat type) int
    }

    class Heros {
        <<abstract>>
        +int Niveau
        +int Experience
        +int Energie
        +int Eclats
        +Inventaire Inventaire
        +Arme? ArmeEquipee
        +Armure? ArmureEquipee
        +GagnerExperience(int xp) bool
        +UtiliserObjet(Objet objet) string
        +Equiper(Arme arme) string
        +Equiper(Armure armure) string
        +UtiliserCompetence(Personnage cible)* string
    }

    class Grondak {
        +UtiliserCompetence(Personnage cible) string
    }
    class Mentharys {
        +UtiliserCompetence(Personnage cible) string
    }
    class Nyxar {
        +UtiliserCompetence(Personnage cible) string
    }

    class Envahisseur {
        <<abstract>>
        +int XpDonnee
        +int EclatsDonnes
        +IReadOnlyList~Objet~ Butin
        +JouerTour(Heros cible)* string
    }

    class Soldat {
        +JouerTour(Heros cible) string
    }
    class Drone {
        #CalculerDegatsRecus(int degats, TypeDegat type) int
        +JouerTour(Heros cible) string
    }
    class Commandant {
        +bool ExosqueletteActif
        +JouerTour(Heros cible) string
    }

    Personnage <|-- Heros
    Personnage <|-- Envahisseur
    Heros <|-- Grondak
    Heros <|-- Mentharys
    Heros <|-- Nyxar
    Envahisseur <|-- Soldat
    Envahisseur <|-- Drone
    Envahisseur <|-- Commandant

    class Objet {
        <<abstract>>
        +string Nom
        +string Description
        +string Symbole*
    }

    class IUtilisable {
        <<interface>>
        +Utiliser(Heros heros) string
    }

    class IEquipable {
        <<interface>>
        +Equiper(Heros heros) string
    }

    class Potion {
        +int SoinPointsDeVie
        +int SoinEnergie
        +Utiliser(Heros heros) string
    }
    class Arme {
        +int BonusAttaque
        +Equiper(Heros heros) string
    }
    class Armure {
        +int BonusDefense
        +Equiper(Heros heros) string
    }
    class BadgeAcces

    Objet <|-- Potion
    Objet <|-- Arme
    Objet <|-- Armure
    Objet <|-- BadgeAcces
    IUtilisable <|.. Potion
    IEquipable <|.. Arme
    IEquipable <|.. Armure

    class Inventaire {
        -List~Objet~ objets
        +int Capacite
        +IReadOnlyList~Objet~ Objets
        +Ajouter(Objet objet) bool
        +Retirer(Objet objet) bool
        +Contient~T~() bool
    }

    class TypeCase {
        <<enumeration>>
        Sol
        Mur
        Porte
        Portail
    }

    class Case {
        +int X
        +int Y
        +TypeCase Type
        +Envahisseur? Envahisseur
        +Caisse? Caisse
        +bool EstFranchissable
        +OuvrirPorte() void
    }

    class Caisse {
        -List~Objet~ contenu
        +int Eclats
        +bool EstVide
        +Ouvrir(Heros heros) string
    }

    class Carte {
        -Case[,] cases
        +string Nom
        +string Theme
        +int Largeur
        +int Hauteur
        +GetCase(int x, int y) Case
        +EstDansLaCarte(int x, int y) bool
    }

    class Combat {
        +Heros Heros
        +Envahisseur Ennemi
        +IReadOnlyList~string~ Journal
        +ResultatCombat Resultat
        +JouerTour(ActionCombat action, Objet? objet) void
    }

    class Partie {
        +Heros Heros
        +Carte ZoneActuelle
        +int PositionX
        +int PositionY
        +Combat? CombatEnCours
        +IReadOnlyList~string~ Journal
        +bool EstGagnee
        +bool EstPerdue
        +Deplacer(Direction direction) void
        +JouerActionCombat(ActionCombat action, Objet? objet) void
    }

    Heros *-- Inventaire
    Inventaire o-- Objet
    Carte *-- Case
    Case --> TypeCase
    Case o-- Envahisseur
    Case o-- Caisse
    Caisse o-- Objet
    Partie *-- Heros
    Partie *-- Carte
    Partie --> Combat
    Combat --> Heros
    Combat --> Envahisseur
```

### Concepts de POO mis en œuvre

| Concept | Application dans Embervault |
|---|---|
| **Encapsulation** | `PointsDeVie` a un `private set` : on ne peut le modifier qu'avec `RecevoirDegats()` et `Soigner()`, qui gardent la valeur entre 0 et le maximum. La liste de l'inventaire est privée et exposée en lecture seule (`IReadOnlyList`). |
| **Héritage** | `Grondak`, `Mentharys` et `Nyxar` héritent de `Heros`, qui hérite de `Personnage`. Les envahisseurs et les objets suivent le même principe. |
| **Abstraction** | `Personnage`, `Heros`, `Envahisseur` et `Objet` sont abstraites : on ne peut pas les instancier directement. |
| **Polymorphisme** | `UtiliserCompetence()` et `JouerTour()` sont redéfinies (`override`) dans chaque sous-classe. `Drone` redéfinit `CalculerDegatsRecus()` pour résister aux attaques physiques. `Combat` manipule des `Heros` et des `Envahisseur` sans connaître leur type exact. |
| **Surcharge** | `Heros.Equiper()` existe en deux versions : une pour `Arme`, une pour `Armure`. |
| **Interfaces** | `IUtilisable` et `IEquipable` décrivent ce qu'un objet sait faire, indépendamment de l'héritage. |
| **Composition** | Une `Partie` contient un `Heros` et des `Carte`. Une `Carte` contient des `Case`. Un `Heros` possède un `Inventaire`. |

### Créer ou modifier une zone

Les zones sont décrites par un simple plan texte de 10 lignes de 10 caractères :

```
##########
#H..S...B#
#.##.##..#
...
```

| Symbole | Signification | Symbole | Signification |
|---|---|---|---|
| `#` | Mur | `B` | Caisse aléatoire |
| `.` | Sol | `K` | Caisse avec badge d'accès |
| `H` | Départ du héros | `S` | Soldat |
| `P` | Porte verrouillée | `D` | Drone |
| `O` | Portail | `C` | Commandant |

### Graphismes en pixel art

| Règle | Valeur |
|---|---|
| Taille d'un sprite | **16 × 16 pixels**, fond transparent, format PNG |
| Affichage | agrandi ×3 (48 × 48) avec `image-rendering: pixelated` pour garder les pixels nets |
| Police | *Press Start 2P* (Google Fonts) |
| Couleurs | braise et cristal (orange, rouge, violet) pour les aliens, gris métal et kaki pour les humains |

Chaque classe donne le chemin de son image avec la propriété `Sprite` (polymorphisme) :

```csharp
public override string Sprite => "sprites/heros/grondak.png";
```

Les sprites actuels sont **provisoires** : il suffit de remplacer un fichier PNG par le vrai dessin, en gardant le même nom.

| Dossier | Fichiers |
|---|---|
| `sprites/heros/` | `grondak.png`, `mentharys.png`, `nyxar.png` |
| `sprites/ennemis/` | `soldat.png`, `drone.png`, `commandant.png`, `commandant-blesse.png` |
| `sprites/tuiles/` | `sol-foret.png`, `mur-foret.png`, `sol-canyon.png`, `mur-canyon.png`, `sol-base.png`, `mur-base.png`, `porte.png`, `portail.png` |
| `sprites/objets/` | `caisse.png`, `potion-vie.png`, `potion-energie.png`, `arme.png`, `armure.png`, `badge.png` |

Outils conseillés : [Piskel](https://www.piskelapp.com) (gratuit, dans le navigateur), LibreSprite ou Aseprite.

---

## ▶️ Exécuter le projet

### Prérequis

- [.NET SDK 8.0](https://dotnet.microsoft.com/download) ou une version plus récente
- Un éditeur : Visual Studio 2022, JetBrains Rider ou VS Code (avec l'extension C# Dev Kit)
- Git

Pour vérifier que .NET est bien installé :

```bash
dotnet --version
```

### Installation et lancement

```bash
# 1. Cloner le dépôt
git clone https://github.com/AbdelhakimLaabidi/Embervault.git
cd Embervault

# 2. Restaurer les dépendances
dotnet restore

# 3. Lancer l'application Blazor
dotnet run --project src/Embervault.Web
```

Ouvrez ensuite dans votre navigateur l'adresse affichée dans le terminal (`http://localhost:5080`).

**Avec Visual Studio** : ouvrez `Embervault.sln`, choisissez `Embervault.Web` comme projet de démarrage, puis appuyez sur **F5**.

### Commandes du jeu

| Action | Touches |
|---|---|
| Se déplacer | Flèches du clavier ou **Z Q S D** |
| Combattre, utiliser un objet | Boutons à l'écran |

---

## 👥 Équipe

| Membre | Responsabilité |
|---|---|
| _à compléter_ | Personnages et combat |
| _à compléter_ | Objets et inventaire |
| _à compléter_ | Monde et partie |
| _à compléter_ | Interface Blazor |

---

## 🗺️ Feuille de route

- [ ] Classes de base (`Personnage`, `Objet`, `Case`)
- [ ] Héros (Grondak, Mentharys, Nyxar) et envahisseurs
- [ ] Objets, inventaire et caisses
- [ ] Carte, zones et déplacements
- [ ] Système de combat
- [ ] Interface Blazor (accueil, carte, combat, inventaire)
- [ ] Équilibrage et tests d'une partie complète
