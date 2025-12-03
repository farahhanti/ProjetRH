namespace ProjetRH.Models ;
public class ModeleML
{
    public int ModeleMLId { get; set; }
    public string Nom { get; set; }
    public string Version { get; set; }
    public DateTime DateEntrainement { get; set; }
    public float Precision { get; set; }
    public string Parametres { get; set; }
}
