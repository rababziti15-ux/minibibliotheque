Bibliotheque b = new();

while (true)
{
    Console.WriteLine("\n--- MENU ---");
    Console.WriteLine("1. Ajouter document");
    Console.WriteLine("2. Afficher tous");
    Console.WriteLine("3. Rechercher");
    Console.WriteLine("4. Supprimer");
    Console.WriteLine("5. Sauvegarder");
    Console.WriteLine("6. Charger");
    Console.WriteLine("7. Quitter");
    Console.Write("Choix : ");

    string choix = Console.ReadLine();

    try
    {
        switch (choix)
        {
            case "1":
                Console.Write("Type (livre/magazine/pdf) : ");
                string type = Console.ReadLine().ToLower();

                Console.Write("Titre : ");
                string titre = Console.ReadLine();
                Console.Write("Auteur : ");
                string auteur = Console.ReadLine();
                Console.Write("Année : ");
                int annee = int.Parse(Console.ReadLine());

                if (type == "livre")
                {
                    Console.Write("Nombre de pages : ");
                    int pages = int.Parse(Console.ReadLine());
                    b.AjouterDocument(new Livre(titre, auteur, annee, pages));
                }
                else if (type == "magazine")
                {
                    Console.Write("Numéro : ");
                    int num = int.Parse(Console.ReadLine());
                    b.AjouterDocument(new Magazine(titre, auteur, annee, num));
                }
                else if (type == "pdf")
                {
                    Console.Write("Taille en Mo : ");
                    double taille = double.Parse(Console.ReadLine());
                    b.AjouterDocument(new DocumentPDF(titre, auteur, annee, taille));
                }
                break;

            case "2":
                b.AfficherTous();
                break;

            case "3":
                Console.Write("Mot-clé : ");
                string mot = Console.ReadLine();
                var results = b.Rechercher(mot);
                results.ForEach(d => d.AfficherDetails());
                break;

            case "4":
                Console.Write("ID du document à supprimer : ");
                Guid id = Guid.Parse(Console.ReadLine());
                b.SupprimerDocument(id);
                Console.WriteLine("Supprimé !");
                break;

            case "5":
                b.Sauvegarder("bibliotheque.txt");
                break;

            case "6":
                b.Charger("bibliotheque.txt");
                break;

            case "7":
                return;

            default:
                Console.WriteLine("Choix invalide.");
                break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Erreur : {ex.Message}");
    }
}
