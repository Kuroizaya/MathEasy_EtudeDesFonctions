namespace MathEasy_EtudeDesFonctions.Models;

public class Etudiant
{
    public int EtudiantId { get; set; }
    public string Nom { get; set; } = "";
    public string Prenom { get; set; } = "";
    public string Email { get; set; } = "";
    public string Niveau { get; set; } = "";
    public List<Tentative> Tentatives { get; set; } = [];
}

public class Chapitre
{
    public int ChapitreId { get; set; }
    public string Titre { get; set; } = "";
    public string Domaine { get; set; } = "";
    public List<Exercice> Exercices { get; set; } = [];
}

public class Exercice
{
    public int ExerciceId { get; set; }
    public int ChapitreId { get; set; }
    public string Enonce { get; set; } = "";
    public string ReponseCorrecte { get; set; } = "";
    public Chapitre? Chapitre { get; set; }
}

public class Tentative
{
    public int TentativeId { get; set; }
    public int EtudiantId { get; set; }
    public int ChapitreId { get; set; }
    public DateTime DateTentative { get; set; } = DateTime.UtcNow;
    public decimal Score { get; set; }
    public Chapitre? Chapitre { get; set; }
    public List<Reponse> Reponses { get; set; } = [];
}

public class Reponse
{
    public int ReponseId { get; set; }
    public int TentativeId { get; set; }
    public int ExerciceId { get; set; }
    public string ReponseDonnee { get; set; } = "";
    public bool EstCorrecte { get; set; }
}
