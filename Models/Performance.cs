namespace ProjetRH.Models ;
public class Performance
{
    public int PerformanceId { get; set; }
    public int EmployeId { get; set; }
    public string Periode { get; set; }
    public DateTime DateEvaluation { get; set; }
    public float NoteGlobale { get; set; }
    public float ObjectifsAtteints { get; set; }
    public string Competences { get; set; }
    public string Commentaires { get; set; }

    public Employe Employe { get; set; }
}
