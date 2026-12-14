# Prism Arena · Stand de tir

> *Test your aim · Beat your record*

Jeu de tir en première personne à position fixe, réalisé avec **Unity 6** dans le cadre du
**Projet 2 · Stand de tir** (consolidation).
Une manche dure 60 secondes : des cibles apparaissent par vagues de plus en plus rapides,
certaines bougent, d'autres demandent deux impacts. Le jeu compte le score et la précision,
et garde le meilleur score.

**Dépôt GitHub :** https://github.com/Marwa-Maqsoudi/Prism-Arena

**Auteur :** Maqsoudi Marwa · ENSAM Casablanca · Masters Technologies Immersives (TI) 

**Enseignant :** Abdelhakim EL Ghayoubi

![Menu principal](docs/menu.png)

## Sommaire

1. [Fonctionnalités](#fonctionnalités)
2. [Installation](#installation)
3. [Contrôles](#contrôles)
4. [Comment jouer](#comment-jouer)
5. [Architecture](#architecture)
6. [Structure du projet](#structure-du-projet)
7. [Points de test](#points-de-test)
8. [Bugs connus et limites](#bugs-connus-et-limites)
9. [Crédits](#crédits)

## Fonctionnalités

- Famille de cibles basée sur une classe abstraite (polymorphisme) : fixe, mobile, renforcée.
- Dégâts via l'interface `IDamageable`.
- Deux modes de tir comparables : **rayon instantané** (hitscan) et **projectile physique**
  (`Rigidbody`, détection de collision *Continuous Dynamic*).
- Réutilisation des projectiles avec `ObjectPool<T>`.
- Générateur de vagues en **coroutine**, sur des points aléatoires, de plus en plus rapide.
- Score, précision et **meilleur score** conservé avec `PlayerPrefs`.
- Écran de résultats avec points par type de cible (**LINQ** `GroupBy`).
- Menu principal, écran des commandes, sons et musique avec bouton ON/OFF.

## Installation

1. Installer **Unity 6** (version utilisée : `6000.6.5f1`) avec Unity Hub.
2. Ouvrir le dossier du projet depuis Unity Hub (*Add project from disk*).
3. Ouvrir la scène `Assets/Scenes/MainMenu` puis appuyer sur **Play**.

Le projet utilise l'Input System et TextMesh Pro (inclus dans le projet).

## Contrôles

| Action | Commande |
|---|---|
| Viser | Souris (le réticule suit la souris) |
| Tirer | Clic gauche |
| Mode instantané (rayon) | Touche **1** |
| Mode orbe (projectile physique) | Touche **2** |

## Comment jouer

1. Dans le menu, cliquer sur **Jouer**. La manche dure **60 secondes**.
2. Toucher les cibles qui apparaissent. Les vagues deviennent de plus en plus rapides.
3. À la fin, l'écran de résultats affiche le score, la précision, les points par type et le record.
4. **Rejouer** relance une manche, **Menu principal** revient au menu.

| Cible | Impacts nécessaires | Points |
|---|---|---|
| Fixe | 1 | 100 |
| Mobile (va-et-vient) | 1 | 150 |
| Renforcée | 2 | 200 |

La précision est le rapport entre les impacts et les tirs. Elle vaut 0 % quand aucun tir n'a été fait.

## Architecture

```mermaid
classDiagram
    class IDamageable {
        <<interface>>
        +TakeDamage(int amount)
    }
    class Target {
        <<abstract>>
        +Health
        +Points
        +Type
    }
    class StaticTarget
    class MovingTarget
    class ArmoredTarget
    class Gun {
        +Fired
    }
    class ProjectilePool
    class EnergyOrb
    class TargetSpawner
    class ScoreKeeper
    class RoundTimer
    class RoundEndUI

    IDamageable <|.. Target
    Target <|-- StaticTarget
    Target <|-- MovingTarget
    Target <|-- ArmoredTarget
    Gun --> ProjectilePool : Get
    ProjectilePool o-- EnergyOrb
    Gun ..> IDamageable : TakeDamage
    TargetSpawner ..> Target : instancie
    ScoreKeeper ..> Gun : écoute Fired
    ScoreKeeper ..> Target : écoute Hit et Destroyed
    RoundEndUI ..> ScoreKeeper : LINQ GroupBy
    RoundEndUI ..> RoundTimer
```

| Classe | Rôle |
|---|---|
| `Target`, `StaticTarget`, `MovingTarget`, `ArmoredTarget` | Famille de cibles (points de vie, points, comportement redéfini) |
| `IDamageable` | L'arme inflige des dégâts sans connaître le type touché |
| `Gun` | Action `Fire` (Input System), tir par rayon ou projectile, événement `Fired` |
| `ProjectilePool`, `EnergyOrb` | Projectile réutilisé avec `ObjectPool<T>`, retour au pool après 3 s |
| `TargetSpawner` | Coroutine de vagues sur des points aléatoires |
| `ScoreKeeper` | Tirs, impacts, score, meilleur score (`PlayerPrefs`) |
| `RoundTimer`, `RoundEndUI` | Minuteur de 60 s et écran de résultats |
| `SoundManager` | Sons du tir, de l'impact et de la fin de manche |
| `MainMenu`, `BackToMenu` | Menu principal, commandes, musique, retour au menu |
| `MouseLook` | Caméra à la souris, présent mais désactivé par défaut |

## Structure du projet

```
Assets/
  Scenes/      MainMenu, PrismArena
  Scripts/     tous les scripts C#
  Prefabs/     cibles et projectile
  Audio/       sons et musique
  UI/          visuels du menu et des panneaux
Packages/
ProjectSettings/
```

## Points de test

Les sept points de test du sujet sont vérifiés dans [TESTS.md](TESTS.md).

## Bugs connus et limites

- En mode orbe, quand les vagues deviennent rapides, le projectile peut ne pas atteindre la cible
  à temps (réglable avec `Projectile Speed` et `Minimum Target Seconds`).
- La précision compte aussi les tirs faits entre deux cibles.
- Le meilleur score est stocké dans les `PlayerPrefs` de la machine (non partagé entre ordinateurs).
- `MouseLook` est inclus mais désactivé : le réticule suit la souris sur l'écran.
- Dans l'éditeur Unity, **Quitter** arrête simplement le mode Play.

## Crédits

- Sons et musique du menu : générés par synthèse.
- Polices des panneaux : Orbitron et Rajdhani (SIL Open Font License).