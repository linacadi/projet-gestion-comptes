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

   ## Diagramme de sequence

```mermaid
sequenceDiagram
    autonumber
    actor Utilisateur
    participant Program
    participant Validation
    participant OperationsBancaires
    participant GestionInterets
    participant CompteBancaire

    Utilisateur->>Program: Lance l'application (Main)
    Program->>CompteBancaire: new CompteBancaire("C001", 1000m)
    Program->>CompteBancaire: new CompteBancaire("C002", 500m)
    Program->>OperationsBancaires: new OperationsBancaires()
    Program->>GestionInterets: new GestionInterets()

    loop Tant que choix != "0"
        Program->>Program: AfficherMenu()
        Program->>Validation: LireChoix()
        loop Saisie invalide (hors 0..7)
            Validation-->>Utilisateur: "Choix invalide. Réessayez :"
        end
        Validation-->>Program: choix

        alt choix == "1" (Solde)
            Program-->>Utilisateur: Affiche compte1.Solde
        else choix == "2" (Dépôt)
            Program->>Validation: LireMontant()
            loop Montant <= 0 ou non numérique
                Validation-->>Utilisateur: "Erreur : entrez un montant positif valide."
            end
            Validation-->>Program: depot
            Program->>OperationsBancaires: Deposer(compte1, depot)
            OperationsBancaires->>CompteBancaire: Solde += depot
            OperationsBancaires->>OperationsBancaires: Historique.Add(...)
            Program-->>Utilisateur: "Dépôt effectué avec succès."
        else choix == "3" (Retrait)
            Program->>Validation: LireMontant()
            Validation-->>Program: retrait
            Program->>OperationsBancaires: Retirer(compte1, retrait)
            OperationsBancaires->>CompteBancaire: Solde -= retrait
            OperationsBancaires->>OperationsBancaires: Historique.Add(...)
            Program-->>Utilisateur: "Retrait effectué avec succès."
        else choix == "4" (Virement)
            Program->>Validation: LireMontant()
            Validation-->>Program: virement
            Program->>OperationsBancaires: Virer(compte1, compte2, virement)
            OperationsBancaires->>OperationsBancaires: Retirer(compte1, virement)
            OperationsBancaires->>OperationsBancaires: Deposer(compte2, virement)
            OperationsBancaires->>OperationsBancaires: Historique.Add(...)
            Program-->>Utilisateur: "Virement effectué avec succès."
        else choix == "5" (Historique)
            Program->>OperationsBancaires: AfficherHistorique()
            OperationsBancaires-->>Utilisateur: Affiche Historique
        else choix == "6" (Intérêts)
            Program->>Validation: LireMontant()
            Validation-->>Program: tauxPourcentage
            Program->>GestionInterets: AppliquerInterets(compte1, taux)
            GestionInterets->>CompteBancaire: Solde += interets
            GestionInterets-->>Program: interets
            Program-->>Utilisateur: Affiche intérêts ajoutés
        else choix == "7" (Frais)
            Program->>Validation: LireMontant()
            Validation-->>Program: frais
            Program->>GestionInterets: PreleverFrais(compte1, frais)
            GestionInterets->>CompteBancaire: Solde -= frais
            Program-->>Utilisateur: "Frais prélevés avec succès."
        else Exception (ArgumentException / InvalidOperationException)
            Program-->>Utilisateur: "Erreur : {ex.Message}"
        end
    end
```