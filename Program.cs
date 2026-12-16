
using System;

namespace ProjetGestionComptes
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // Création de deux comptes pour tester les opérations
            CompteBancaire compte1 = new CompteBancaire("C001", 1000m);
            CompteBancaire compte2 = new CompteBancaire("C002", 500m);

            OperationsBancaires operations = new OperationsBancaires();
            GestionInterets gestion = new GestionInterets();

            string choix;

            do
            {
                AfficherMenu();
                choix = Validation.LireChoix();

                try
                {
                    switch (choix)
                    {
                        case "1":
                            Console.WriteLine($"Solde du compte : {compte1.Solde:F2} $");
                            break;

                        case "2":
                            Console.Write("Montant du dépôt : ");
                            decimal depot = Validation.LireMontant("Montant du dépôt : ");
                            operations.Deposer(compte1, depot);
                            Console.WriteLine("Dépôt effectué avec succès.");
                            break;

                        case "3":
                            Console.Write("Montant du retrait : ");
                            decimal retrait = Validation.LireMontant("Montant du retrait : ");
                            operations.Retirer(compte1, retrait);
                            Console.WriteLine("Retrait effectué avec succès.");
                            break;

                        case "4":
                            Console.Write("Montant du virement : ");
                            decimal virement = Validation.LireMontant("Montant du virement : ");
                            operations.Virer(compte1, compte2, virement);
                            Console.WriteLine("Virement effectué avec succès.");
                            break;

                        case "5":
                            operations.AfficherHistorique();
                            break;

                        case "6":
                            Console.Write("Taux d'intérêt en pourcentage : ");
                            decimal taux = Validation.LireMontant("Taux d'intérêt en pourcentage : ") / 100m;
                            decimal interets = gestion.AppliquerInterets(compte1, taux);
                            Console.WriteLine($"Intérêts ajoutés : {interets:F2} $");
                            break;

                        case "7":
                            Console.Write("Montant des frais : ");
                            decimal frais = Validation.LireMontant("Montant des frais : ");
                            gestion.PreleverFrais(compte1, frais);
                            Console.WriteLine("Frais prélevés avec succès.");
                            break;

                        case "0":
                            Console.WriteLine("Merci et au revoir !");
                            break;

                        default:
                            Console.WriteLine("Choix invalide.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Erreur : {ex.Message}");
                }

            } while (choix != "0");
        }

        // Affiche les fonctionnalités disponibles
        public static void AfficherMenu()
        {
            Console.WriteLine();
            Console.WriteLine("====================================");
            Console.WriteLine("    GESTION DE COMPTES BANCAIRES");
            Console.WriteLine("====================================");
            Console.WriteLine("1. Consulter le solde");
            Console.WriteLine("2. Effectuer un dépôt");
            Console.WriteLine("3. Effectuer un retrait");
            Console.WriteLine("4. Effectuer un virement");
            Console.WriteLine("5. Consulter l'historique");
            Console.WriteLine("6. Appliquer les intérêts");
            Console.WriteLine("7. Prélever les frais bancaires");
            Console.WriteLine("0. Quitter");
            Console.WriteLine("====================================");
            Console.Write("Votre choix : ");
        }
    }
}
