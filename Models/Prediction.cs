namespace ProjetRH.Models ;
public class Prediction
{
    public int PredictionId { get; set; }
    public int EmployeId { get; set; }
    public DateTime DatePrediction { get; set; }
    public string TypeRisque { get; set; }
    public float Probabilite { get; set; }
    public string Facteurs { get; set; }
    public string Recommandations { get; set; }

    public Employe Employe { get; set; }
}
