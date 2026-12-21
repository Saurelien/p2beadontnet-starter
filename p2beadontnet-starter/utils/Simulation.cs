namespace p2beadontnet_starter.Utils;

public static class Simulation
{
    public static decimal CalculerEpargneMensuelle(decimal revenu, decimal moyenneMensuelle)
    {
        return revenu - moyenneMensuelle;
    }
    
    public static int CalculerMoisNecessaires(decimal prix, decimal epargneMensuelle)
    {
        if (epargneMensuelle <= 0)
        {
            return 0;
        }

        return (int)Math.Ceiling(prix / epargneMensuelle);
    }
    // formule du readme du projet
    //3. Simulation de prêt immobilier
    //Lorsque l'utilisateur choisit Simulation prêt immobilier, demandez son revenu net mensuel, le taux annuel en pourcentage et la durée du prêt en années.
    //
    //    Calculez d'abord :

    //la dépense moyenne mensuelle de la catégorie housing ;
    //l'épargne mensuelle disponible ;
    //la mensualité théorique du prêt : épargne mensuelle + dépense logement.
    //    La mensualité retenue ne doit jamais dépasser 35 % du revenu mensuel :
    //
    //mensualité retenue = min(mensualité théorique, revenu mensuel * 0,35)
    //
    //Pour n = durée en années * 12 et r = taux annuel / 100 / 12, utilisez la formule suivante :
    //
    //si r = 0 : capital = mensualité retenue * n ;
    // : capital = mensualité retenue * (1 - (1 + r)^(-n)) / r.
    //Affichez le montant empruntable. Vous pouvez également afficher le total payé et le coût du crédit si ces valeurs sont calculées.
    public static decimal CalculeMensualite(decimal epargneMensuelle, decimal depenseLogement, decimal revenu)
    {
        decimal mensualite = epargneMensuelle + depenseLogement;
        decimal plafondEndettement = revenu * 0.35m;
        if (mensualite > plafondEndettement)
        {
            mensualite = plafondEndettement;
        }
        return mensualite;
    }
    public static decimal CalculeCapitalEmpruntable(decimal mensualite, decimal tauxAnnuel, int dureeEnAnnee)
    {
        int n = dureeEnAnnee * 12;
        decimal r = tauxAnnuel / 100 / 12;

        if (r == 0)
        {
            return mensualite * n;
        }

        // (1 + r)^n : on multiplie (1 + r) par lui-même n fois
        decimal puissance = 1;
        for (int i = 0; i < n; i++)
        {
            puissance = puissance * (1 + r);
        }

        // (1 + r)^(-n) = 1 / (1 + r)^n
        decimal facteur = 1 / puissance;

        // capital = mensualité retenue × (1 - (1 + r)^(-n)) / r
        decimal capital = mensualite * (1 - facteur) / r;

        return capital;
    }
}

