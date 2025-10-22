using System;

public class Lettre : ObjetPostal
{
    private bool urgent;

    public Lettre(string nomDestinataire, string adresseDestinataire, int codePostal, string villeDestination, bool recommande, bool urgent)
        : base(nomDestinataire, adresseDestinataire, codePostal, villeDestination, recommande)
    {
        this.urgent = urgent;
    }

    
    public override double Prix()
    {
        double prix = 0.53; 

        if (recommande)
            prix += 1.5;

        if (urgent)
            prix += 0.6;

        return prix;
    }

    public override string ToString()
    {
        return base.ToString() + $", Urgent: {urgent}, Prix: {Prix()} euros";
    }
}
