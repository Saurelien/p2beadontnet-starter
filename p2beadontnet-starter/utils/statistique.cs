namespace p2beadontnet_starter.Utils;

public static class Statistiques
{
    public static decimal CalculerTotal(IReadOnlyCollection<Expense> expenses)
    {
        decimal total = 0;

        foreach (var depense in expenses)
        {
            total = total + depense.Amount;
        }

        return total;
    }

    public static string ExtraireMois(Expense expenses)
    {
        return expenses.Date.ToString("MM/yyyy");
    }

    public static int CompterMois(IReadOnlyCollection<Expense> expenses)
    {
        var mois = new HashSet<string>(); // ignore les doublons

        foreach (var depense in expenses)
        {
            mois.Add(ExtraireMois(depense));
        }

        return mois.Count;
    }
    
    public static Dictionary<string, decimal> CalculerTotalParCategorie(IReadOnlyCollection<Expense> expenses)
    {
        var totaux = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);

        foreach (var depense in expenses)
        {
            string categorie = depense.Category;
            decimal montant = depense.Amount;

            if (totaux.ContainsKey(categorie))
            {
                totaux[categorie] = totaux[categorie] + montant;
            }
            else
            {
                totaux[categorie] = montant;
            }
        }

        return totaux;
    }
    public static decimal CalculerMoyenneMensuelle(decimal montant, int nombreMois)
    {
        if (nombreMois == 0)
        {
            return 0;
        }

        return montant / nombreMois;
    }
}