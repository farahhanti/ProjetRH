namespace ProjetRH.Models ;

public class Absence
{
    public int AbsenceId { get; set; }
    public int EmployeId { get; set; }
    public DateTime DateDebut { get; set; }
    public DateTime DateFin { get; set; }
    public string Type { get; set; }
    public string Motif { get; set; }
    public string Statut { get; set; }
    public string Justificatif { get; set; }

    public Employe Employe { get; set; }
}
