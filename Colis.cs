
using System;

public class Colis : ObjetPostal
{
    private double poids; 

    public Colis(string nomDestinataire, string adresseDestinataire, int codePostal, string villeDestination, bool recommande, double poids)
        : base(nomDestinataire, adresseDestinataire, codePostal, villeDestination, recommande)
    {
        this.poids = poids;
    }

    public override double Prix()
    {
        double prix = 0.8 * (poids / 100); 

        if (recommande)
            prix += 3;

        return prix;
    }

    public override string ToString()
    {
        return base.ToString() + $", Poids: {poids}g, Prix: {Prix()} euros";
    }
}
