using System;

namespace ProjetGestionComptes
{
    // Calcule les intérêts annuels et les frais de tenue de compte
    public class GestionInterets
    {
        // Applique un taux d'intérêt (ex. 0.03m pour 3 %) au solde du compte
        public decimal AppliquerInterets(CompteBancaire compte, decimal tauxAnnuel)
        {
            if (tauxAnnuel < 0m) throw new ArgumentException("Taux invalide.");
            decimal interets = Math.Round(compte.Solde * tauxAnnuel, 2);
            compte.Solde += interets;
            return interets;
        }

        // Prélève les frais mensuels fixes si le solde est suffisant
        public void PreleverFrais(CompteBancaire compte, decimal fraisMensuels)
        {
            if (fraisMensuels < 0m) throw new ArgumentException("Frais invalides.");
            if (compte.Solde < fraisMensuels) throw new InvalidOperationException("Solde insuffisant pour les frais.");
            compte.Solde -= fraisMensuels;
        }
    }
}