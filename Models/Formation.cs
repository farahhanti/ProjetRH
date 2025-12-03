namespace ProjetRH.Models ;
public class Formation
{
    public int FormationId { get; set; }
    public string Titre { get; set; }
    public string Description { get; set; }
    public DateTime DateDebut { get; set; }
    public DateTime DateFin { get; set; }
    public int Duree { get; set; }
    public string Lieu { get; set; }
    public float Cout { get; set; }
    public string Statut { get; set; }
}
