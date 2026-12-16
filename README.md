# Projet : Gestion de Comptes Bancaires

## Description
Application console en C# (.NET) permettant de gerer des comptes bancaires, d'effectuer des operations courantes (depots, retraits, virements), de consulter l'historique des transactions et d'appliquer les interets et frais mensuels.

## Equipe et repartition du projet
- **Lina Ait Cadi** (`feature/lina`) : Structure de base du projet et gestion des comptes (`CompteBancaire.cs`).
- **Abderrahman Wazzani** (`feature/operations-bancaires`, `feature/calcul-interets`) : Operations bancaires, historique des transactions (`OperationsBancaires.cs`) et calcul des interets et frais (`GestionInterets.cs`).
- **Abdellah Darifi** (`feature/Abdellah`) : Interface console (menu) et validation des saisies (`Program.cs`).

## Fonctionnalites
- Creation et gestion d'un compte bancaire (titulaire, numero, solde).
- Depot, retrait (avec verification du solde) et virement entre comptes.
- Affichage de l'historique des transactions.
- Calcul des interets annuels et prelevement des frais mensuels.
- Menu interactif en console avec validation des entrees.

## Technologies utilisees
- **Langage :** C# (.NET)
- **Outils :** Visual Studio Code / Visual Studio
- **Versioning :** Git & GitHub (branches `feature/*` et Pull Requests)

## Installation et execution
1. Cloner le depot :
   ```bash
   git clone https://github.com/linacadi/projet-gestion-comptes.git
   cd projet-gestion-comptes
    ```
   2. Lancer l'application :
   ```bash
   dotnet run
   ```