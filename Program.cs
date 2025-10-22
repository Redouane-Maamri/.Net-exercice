using System;

class Program
{
    static void Main()
    {
        while (true)
        {
            Console.WriteLine(" MENU POSTE:");
            Console.WriteLine("1 Envoyer une lettre");
            Console.WriteLine("2 Envoyer un colis");
            Console.WriteLine("3 Quitter");
            Console.Write(" Votre choix: ");
            int choix = int.Parse(Console.ReadLine());

            if (choix == 3)
            {
                Console.WriteLine("Merci et à bientôt !");
                break;
            }

            Console.Write("Nom du destinataire: ");
            string nom = Console.ReadLine();
            Console.Write("Adresse: ");
            string adresse = Console.ReadLine();
            Console.Write("Code postal: ");
            int codePostal = int.Parse(Console.ReadLine());
            Console.Write("Ville: ");
            string ville = Console.ReadLine();
            Console.Write("Recommandé (true/false): ");
            bool recommande = bool.Parse(Console.ReadLine());

            ObjetPostal objet = null;

            if (choix == 1)
            {
                Console.Write("Urgent (true/false): ");
                bool urgent = bool.Parse(Console.ReadLine());
                objet = new Lettre(nom, adresse, codePostal, ville, recommande, urgent);
            }
            else if (choix == 2)
            {
                Console.Write("Poids (en grammes): ");
                double poids = double.Parse(Console.ReadLine());
                objet = new Colis(nom, adresse, codePostal, ville, recommande, poids);
            }

            Console.WriteLine("\n--- Détails de l'objet postal ---");
            Console.WriteLine(objet.ToString());
        }
    }
}
