using System;
using System.Collections.Generic;

namespace GestionComptesBancaires
{
    /// <summary>
    /// Représente un compte bancaire avec ses informations principales, son solde et l'historique de ses transactions.
    /// </summary>
    public class CompteBancaire
    {
        /// <summary>
        /// Identifiant unique du compte bancaire.
        /// </summary>
        public string NumeroCompte { get; private set; }

        /// <summary>
        /// Nom du titulaire du compte.
        /// </summary>
        public string Titulaire { get; set; }

        /// <summary>
        /// Solde actuel du compte.
        /// </summary>
        public decimal Solde { get; set; }

        /// <summary>
        /// Liste chronologique des transactions enregistrées sur le compte.
        /// </summary>
        public List<string> HistoriqueTransactions { get; private set; }

        /// <summary>
        /// Initialise un nouveau compte bancaire après validation des paramètres d'entrée.
        /// </summary>
        /// <param name="numeroCompte">Numéro du compte (non vide).</param>
        /// <param name="titulaire">Nom du titulaire (non vide).</param>
        /// <param name="soldeInitial">Solde de départ (par défaut 0, ne doit pas être négatif).</param>
        /// <exception cref="ArgumentException">Levée si le numéro, le titulaire est vide ou si le solde initial est négatif.</exception>
        public CompteBancaire(string numeroCompte, string titulaire, decimal soldeInitial = 0)
        {
            // Vérifie que le numéro de compte est renseigné
            if (string.IsNullOrWhiteSpace(numeroCompte))
                throw new ArgumentException("Le numero de compte est obligatoire.");

            // Vérifie que le nom du titulaire est renseigné
            if (string.IsNullOrWhiteSpace(titulaire))
                throw new ArgumentException("Le nom du titulaire est obligatoire.");

            // Empêche la création d'un compte avec un solde initial négatif
            if (soldeInitial < 0)
                throw new ArgumentException("Le solde initial ne peut pas etre negatif.");

            NumeroCompte = numeroCompte;
            Titulaire = titulaire;
            Solde = soldeInitial;
            HistoriqueTransactions = new List<string>();

            // Enregistre la création du compte dans l'historique initial
            AjouterTransaction($"Creation du compte avec un solde initial de {soldeInitial:C}");
        }

        /// <summary>
        /// Ajoute une entrée horodatée dans l'historique des transactions du compte.
        /// </summary>
        /// <param name="description">Description de l'opération effectuée.</param>
        public void AjouterTransaction(string description)
        {
            // Formate la transaction avec la date et l'heure courantes
            string entree = $"[{DateTime.Now:yyyy-MM-dd HH:mm}] {description}";
            HistoriqueTransactions.Add(entree);
        }

        /// <summary>
        /// Affiche les informations principales du compte (numéro, titulaire et solde) dans la console.
        /// </summary>
        public void AfficherInfos()
        {
            Console.WriteLine($"Compte N° : {NumeroCompte} | Titulaire : {Titulaire} | Solde : {Solde:C}");
        }

        /// <summary>
        /// Affiche l'ensemble des transactions enregistrées pour ce compte dans la console.
        /// </summary>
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