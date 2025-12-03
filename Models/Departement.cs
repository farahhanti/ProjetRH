namespace ProjetRH.Models ;

public class Departement
{
    public int DepartementId { get; set; }
    public string Nom { get; set; }
    public string Description { get; set; }
    public float Budget { get; set; }

    public ICollection<Employe> Employes { get; set; }
}
