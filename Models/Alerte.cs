namespace ProjetRH.Models ;
public class Alerte
{
    public int AlerteId { get; set; }
    public string Type { get; set; }
    public string Niveau { get; set; }
    public string Message { get; set; }
    public string Destinataire { get; set; }
    public DateTime DateCreation { get; set; }
    public string Statut { get; set; }
}

