namespace ProjetRH.Models ;
public class Utilisateur
{
    public int UtilisateurId { get; set; }
    public string Username { get; set; }
    public string Password { get; set; }
    public string Role { get; set; }
    public string Email { get; set; }
    public bool Actif { get; set; }
}
