
using System;

namespace ProjetGestionComptes
{
    // Gère la validation des saisies de l'utilisateur.
    public static class Validation
    {
        // Vérifie que le montant saisi est un nombre positif.
        public static decimal LireMontant(string message)
        {
            decimal montant;

            while (true)
            {
                Console.Write(message);
                string? saisie = Console.ReadLine();

                if (saisie == null)
                    throw new InvalidOperationException("Saisie interrompue.");

                if (decimal.TryParse(saisie, out montant)
                    && montant > 0)
                {
                    return montant;
                }

                Console.WriteLine("Erreur : entrez un montant positif valide.");
            }
        }

        // Vérifie que le choix correspond à une option du menu.
        public static string LireChoix()
        {
            while (true)
            {
                string? choix = Console.ReadLine();

                if (choix == null)
                    return "0";

                if (int.TryParse(choix, out int numero)
                    && numero >= 0 && numero <= 7)
                {
                    return numero.ToString();
                }

                Console.Write("Choix invalide. Réessayez : ");
            }
        }
    }
}
