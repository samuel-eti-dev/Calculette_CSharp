# Projet Calculette — Application console en C#

## Description

Calculette en ligne de commande développée en C# dans le cadre de la découverte du langage à l'Université Paris 8.

L'utilisateur saisit deux entiers et un opérateur arithmétique. Le programme effectue le calcul et affiche le résultat, en gérant les erreurs de saisie et la division par zéro.

---

## Fonctionnalités

- Saisie de deux entiers par l'utilisateur
- Saisie d'un opérateur arithmétique (+, -, *, /)
- Calcul et affichage du résultat
- Gestion des erreurs de saisie (entrée non numérique) via `int.TryParse`
- Gestion de la division par zéro
- Gestion des opérateurs non reconnus

---

## Technologies utilisées

| Technologie | Utilité |
|---|---|
| C# (.NET 9) | Langage principal |
| Console | Lecture des entrées et affichage des résultats |
| int.TryParse | Validation et conversion des entrées utilisateur |
| switch | Sélection de l'opération selon l'opérateur saisi |

---

## Structure du projet

```
Calculette/
├── Program.cs              # Point d'entrée, appel de la calculette
├── Calculette.cs           # Classe statique contenant la logique de calcul
└── Calculette.csproj       # Configuration du projet .NET 9
```

---

## Prérequis

- .NET 9 SDK

---

## Compilation et exécution

```bash
cd Calculette
dotnet build
dotnet run
```

---

## Exemple d'utilisation

```
Entrez le premier nombre : 10
Entrez un opérateur (+, -, *, /) : /
Entrez le deuxième nombre : 3
Résultat : 10 / 3 = 3,3333333333333335
```

---

## Gestion des erreurs

| Cas | Message affiché |
|---|---|
| Saisie non numérique | Entrée invalide pour le premier/deuxième nombre ! |
| Opérateur vide | Opérateur invalide ! |
| Opérateur non reconnu | Opérateur non reconnu ! |
| Division par zéro | Erreur : division par zéro ! |

---

## Architecture du code

### Classe `Calculette` (statique)

Contient la méthode `Calcul()` qui gère l'intégralité de la logique :
- Lecture et validation des deux entiers via `int.TryParse`
- Lecture et validation de l'opérateur
- Calcul via un `switch` sur l'opérateur
- Affichage du résultat formaté

### Classe `Program`

Point d'entrée du programme, appelle simplement `Calculette.Calcul()`.

---

## Auteur

Samuel Etienne

Projet réalisé dans le cadre de la Licence Informatique — Découverte du C#  
Université Paris 8 — Vincennes à Saint-Denis  
Année : 2024

---

## Ce que j'ai appris

- Découvrir la syntaxe de base du C# et les différences avec le C et Python
- Utiliser `int.TryParse` pour valider les entrées utilisateur sans exception
- Structurer un projet en plusieurs fichiers avec des classes statiques
- Manipuler les types `string`, `int` et `double` en C#
- Gérer les cas limites (division par zéro, opérateur inconnu) de manière propre
