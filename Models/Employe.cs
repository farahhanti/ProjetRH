namespace ProjetRH.Models ;
public class Employe
{
    public int EmployeId { get; set; }
    public string Matricule { get; set; }
    public string Nom { get; set; }
    public string Prenom { get; set; }
    public string Email { get; set; }
    public string Telephone { get; set; }
    public DateTime DateEmbauche { get; set; }
    public string Poste { get; set; }
    public int DepartementId { get; set; }
    public float Salaire { get; set; }
    public string Statut { get; set; }

    public Departement Departement { get; set; }
    public ICollection<Absence> Absences { get; set; }
    public ICollection<Performance> Performances { get; set; }
    public ICollection<Prediction> Predictions { get; set; }
}
