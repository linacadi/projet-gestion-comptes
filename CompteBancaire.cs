using System;
using System.Collections.Generic;

namespace GestionComptesBancaires
{
    public class CompteBancaire
    {
        public string NumeroCompte { get; private set; }
        public string Titulaire { get; set; }
        public decimal Solde { get; set; }
        public List<string> HistoriqueTransactions { get; private set; }

        public CompteBancaire(string numeroCompte, string titulaire, decimal soldeInitial = 0)
        {
            if (string.IsNullOrWhiteSpace(numeroCompte))
                throw new ArgumentException("Le numero de compte est obligatoire.");

            if (string.IsNullOrWhiteSpace(titulaire))
                throw new ArgumentException("Le nom du titulaire est obligatoire.");

            if (soldeInitial < 0)
                throw new ArgumentException("Le solde initial ne peut pas etre negatif.");

            NumeroCompte = numeroCompte;
            Titulaire = titulaire;
            Solde = soldeInitial;
            HistoriqueTransactions = new List<string>();

            AjouterTransaction($"Creation du compte avec un solde initial de {soldeInitial:C}");
        }

        public void AjouterTransaction(string description)
        {
            string entree = $"[{DateTime.Now:yyyy-MM-dd HH:mm}] {description}";
            HistoriqueTransactions.Add(entree);
        }

        public void AfficherInfos()
        {
            Console.WriteLine($"Compte N° : {NumeroCompte} | Titulaire : {Titulaire} | Solde : {Solde:C}");
        }

        public void AfficherHistorique()
        {
            Console.WriteLine($"\n--- Historique du compte {NumeroCompte} ({Titulaire}) ---");
            foreach (string transaction in HistoriqueTransactions)
            {
                Console.WriteLine(transaction);
            }
        }
    }
}