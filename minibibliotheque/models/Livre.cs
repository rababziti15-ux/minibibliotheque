public class Livre : Document
{
    public int NombrePages { get; set; }

    public Livre(string titre, string auteur, int annee, int nbPages)
        : base(titre, auteur, annee)
    {
        NombrePages = nbPages;
    }

    public override void AfficherDetails()
    {
        Console.WriteLine($"[Livre] {Titre} - {Auteur} ({Annee}) - {NombrePages} pages - ID:{Id}");
    }
}
