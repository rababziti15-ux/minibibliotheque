using System.Text;

public class Bibliotheque
{
    public List<Document> Documents { get; set; } = new();

    public void AjouterDocument(Document d)
    {
        Documents.Add(d);
    }

    public void SupprimerDocument(Guid id)
    {
        var doc = Documents.FirstOrDefault(d => d.Id == id);

        if (doc == null)
            throw new DocumentNonTrouveException("Document introuvable !");

        Documents.Remove(doc);
    }

    public List<Document> Rechercher(string motCle)
    {
        var results = Documents
            .Where(d => d.Titre.Contains(motCle, StringComparison.OrdinalIgnoreCase)
                     || d.Auteur.Contains(motCle, StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (results.Count == 0)
            throw new DocumentNonTrouveException("Aucun document trouvé.");

        return results;
    }

    public void AfficherTous()
    {
        if (Documents.Count == 0)
        {
            Console.WriteLine("La bibliothèque est vide.");
            return;
        }

        foreach (var doc in Documents)
            doc.AfficherDetails();
    }

    // -------------------------
    // SAUVEGARDE CSV
    // -------------------------
    public void Sauvegarder(string cheminFichier)
    {
        Console.WriteLine("Sauvegarde dans : " + Path.GetFullPath(cheminFichier));

        try
        {
            using FileStream fs = new FileStream(cheminFichier, FileMode.Create);
            using StreamWriter sw = new StreamWriter(fs);

            foreach (var doc in Documents)
            {
                if (doc is Livre l)
                    sw.WriteLine($"Livre;{l.Id};{l.Titre};{l.Auteur};{l.Annee};{l.NombrePages}");

                else if (doc is Magazine m)
                    sw.WriteLine($"Magazine;{m.Id};{m.Titre};{m.Auteur};{m.Annee};{m.Numero}");

                else if (doc is DocumentPDF p)
                    sw.WriteLine($"PDF;{p.Id};{p.Titre};{p.Auteur};{p.Annee};{p.TailleEnMo}");
            }

            Console.WriteLine("Sauvegarde terminée !");
        }
        catch (IOException ex)
        {
            Console.WriteLine("Erreur IO : " + ex.Message);
        }
    }

    // -------------------------
    // CHARGEMENT
    // -------------------------
    public void Charger(string cheminFichier)
    {
        if (!File.Exists(cheminFichier))
            throw new FileNotFoundException("Fichier de sauvegarde introuvable.");

        Documents.Clear();

        using StreamReader sr = new StreamReader(cheminFichier);

        string? ligne;
        while ((ligne = sr.ReadLine()) != null)
        {
            string[] parts = ligne.Split(';');

            if (parts.Length < 6)
                throw new FormatException("Format de fichier incorrect.");

            string type = parts[0];

            switch (type)
            {
                case "Livre":
                    Documents.Add(new Livre(parts[2], parts[3], int.Parse(parts[4]), int.Parse(parts[5])) { Id = Guid.Parse(parts[1]) });
                    break;

                case "Magazine":
                    Documents.Add(new Magazine(parts[2], parts[3], int.Parse(parts[4]), int.Parse(parts[5])) { Id = Guid.Parse(parts[1]) });
                    break;

                case "PDF":
                    Documents.Add(new DocumentPDF(parts[2], parts[3], int.Parse(parts[4]), double.Parse(parts[5])) { Id = Guid.Parse(parts[1]) });
                    break;

                default:
                    throw new Exception("Type de document inconnu.");
            }
        }

        Console.WriteLine("Chargement terminé !");
    }
}
