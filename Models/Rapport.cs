namespace ProjetRH.Models ;

public class Rapport
{
    public int RapportId { get; set; }
    public string Titre { get; set; }
    public string Type { get; set; }
    public DateTime DateGeneration { get; set; }
    public string Periode { get; set; }
    public string Contenu { get; set; }
    public string Format { get; set; }
}
