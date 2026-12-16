using System;
using System.Collections.Generic;

namespace ProjetGestionComptes
{
    // Représente un compte bancaire simple
    public class CompteBancaire
    {
        public string Numero { get; set; }
        public decimal Solde { get; set; }

        public CompteBancaire(string numero, decimal soldeInitial = 0m)
        {
            Numero = numero;
            Solde = soldeInitial;
        }
    }

    // Gère les opérations bancaires et garde l'historique
    public class OperationsBancaires
    {
        // Liste qui enregistre chaque opération effectuée
        public List<string> Historique { get; } = new();

        // Ajoute un montant positif au compte et enregistre l'opération
        public void Deposer(CompteBancaire compte, decimal montant)
        {
            if (compte is null) throw new ArgumentNullException(nameof(compte));
            if (montant <= 0m) throw new ArgumentException("Montant invalide.");
            compte.Solde += montant;
            Historique.Add($"DEPOT {montant} sur {compte.Numero}");
        }

        // Retire un montant si le solde est suffisant et enregistre l'opération
        public void Retirer(CompteBancaire compte, decimal montant)
        {
            if (compte is null) throw new ArgumentNullException(nameof(compte));
            if (montant <= 0m) throw new ArgumentException("Montant invalide.");
            if (montant > compte.Solde) throw new InvalidOperationException("Solde insuffisant.");
            compte.Solde -= montant;
            Historique.Add($"RETRAIT {montant} sur {compte.Numero}");
        }

        // Transfère un montant entre deux comptes et enregistre le virement
        public void Virer(CompteBancaire source, CompteBancaire destination, decimal montant)
        {
            if (source is null) throw new ArgumentNullException(nameof(source));
            if (destination is null) throw new ArgumentNullException(nameof(destination));
            if (source.Numero == destination.Numero) throw new InvalidOperationException("Comptes identiques.");
            Retirer(source, montant);
            Deposer(destination, montant);
            Historique.Add($"VIREMENT {montant} de {source.Numero} vers {destination.Numero}");
        }
        // Affiche toutes les opérations enregistrées
        public void AfficherHistorique()
        {
            foreach (var op in Historique)
            {
                Console.WriteLine(op);
            }
        }
    }

}


