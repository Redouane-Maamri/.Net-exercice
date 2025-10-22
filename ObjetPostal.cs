using System;

public abstract class ObjetPostal
{

    protected string nomDestinataire;
    protected string adresseDestinataire;
    protected int codePostal;
    protected string villeDestination;
    protected bool recommande;


    public ObjetPostal(string nomDestinataire, string adresseDestinataire, int codePostal, string villeDestination, bool recommande)
    {
        this.nomDestinataire = nomDestinataire;
        this.adresseDestinataire = adresseDestinataire;
        this.codePostal = codePostal;
        this.villeDestination = villeDestination;
        this.recommande = recommande;
    }

    public abstract double Prix();

    public override string ToString()
    {
        return $"Destinataire: {nomDestinataire}, Adresse: {adresseDestinataire}, Code Postal: {codePostal}, Ville: {villeDestination}, Recommandé: {recommande}";
    }
}
